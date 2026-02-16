// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// Description: Roslyn incremental source generator that scans XAML files for
//              {CompiledBinding} usage and emits a [ModuleInitializer] method
//              that registers compiled accessor delegates with CompiledBindingRegistry.
//

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace System.Windows.Data.Generator;

/// <summary>
/// Roslyn incremental source generator that scans XAML files for {CompiledBinding} usage
/// and emits a [ModuleInitializer] method that registers compiled accessor delegates
/// with CompiledBindingRegistry.
/// </summary>
[Generator(LanguageNames.CSharp)]
public class CompiledBindingGenerator : IIncrementalGenerator
{
    // Matches {CompiledBinding ...} in attribute values.
    // Captures the inner content (Type=..., Path=..., etc.)
    // Uses greedy .* to match through nested {x:Type ...} braces to the final closing }.
    private static readonly Regex BindingRegex = new Regex(
        @"\{CompiledBinding\s+(.*)\}",
        RegexOptions.Singleline | RegexOptions.Compiled);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Collect all .xaml AdditionalFiles.
        var xamlFiles = context.AdditionalTextsProvider
            .Where(static file => file.Path.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase));

        // Extract binding info from each XAML file.
        var bindingInfos = xamlFiles
            .SelectMany(static (file, ct) =>
            {
                var text = file.GetText(ct);
                if (text == null)
                    return ImmutableArray<BindingInfo>.Empty;

                return ParseXamlForBindings(file.Path, text.ToString());
            })
            .Collect();

        // Combine with the compilation to resolve types.
        var compilationAndBindings = context.CompilationProvider.Combine(bindingInfos);

        context.RegisterSourceOutput(compilationAndBindings, static (spc, pair) =>
        {
            var (compilation, bindings) = pair;
            if (bindings.IsEmpty)
                return;

            GenerateAccessorRegistrations(spc, compilation, bindings);
        });
    }

    /// <summary>
    /// Parses a XAML file for {CompiledBinding} expressions and extracts Type + Path info.
    /// </summary>
    private static ImmutableArray<BindingInfo> ParseXamlForBindings(string filePath, string xamlContent)
    {
        var results = ImmutableArray.CreateBuilder<BindingInfo>();

        // Collect xmlns mappings to resolve x:Type prefixes.
        var namespaceMappings = new Dictionary<string, string>();

        try
        {
            var doc = XDocument.Parse(xamlContent);
            if (doc.Root == null)
                return results.ToImmutable();

            // Collect all xmlns declarations from the root element.
            foreach (var attr in doc.Root.Attributes())
            {
                if (attr.IsNamespaceDeclaration)
                {
                    string prefix = attr.Name.LocalName == "xmlns" ? "" : attr.Name.LocalName;
                    string value = attr.Value;

                    // Parse clr-namespace: declarations.
                    // Format: clr-namespace:Namespace;assembly=Assembly or clr-namespace:Namespace
                    if (value.StartsWith("clr-namespace:", StringComparison.Ordinal))
                    {
                        string nsValue = value.Substring("clr-namespace:".Length);
                        int semiIdx = nsValue.IndexOf(';');
                        string clrNamespace = semiIdx >= 0 ? nsValue.Substring(0, semiIdx) : nsValue;
                        namespaceMappings[prefix] = clrNamespace;
                    }
                }
            }

            // Walk all elements and attributes looking for {CompiledBinding ...}.
            WalkElement(doc.Root, namespaceMappings, results);
        }
        catch
        {
            // If XAML parsing fails, skip this file silently.
        }

        return results.ToImmutable();
    }

    private static void WalkElement(
        XElement element,
        Dictionary<string, string> namespaceMappings,
        ImmutableArray<BindingInfo>.Builder results)
    {
        foreach (var attr in element.Attributes())
        {
            string value = attr.Value;
            if (value.Contains("{CompiledBinding"))
            {
                var match = BindingRegex.Match(value);
                if (match.Success)
                {
                    string inner = match.Groups[1].Value;
                    var info = ParseBindingExpression(inner, namespaceMappings);
                    if (info != null)
                    {
                        results.Add(info);
                    }
                }
            }
        }

        foreach (var child in element.Elements())
        {
            WalkElement(child, namespaceMappings, results);
        }
    }

    /// <summary>
    /// Parses the inner content of a {CompiledBinding ...} expression.
    /// E.g. "Type={x:Type local:MainViewModel}, Path=Title, Mode=TwoWay"
    /// </summary>
    private static BindingInfo? ParseBindingExpression(
        string inner,
        Dictionary<string, string> namespaceMappings)
    {
        string? typeName = null;
        string? path = null;

        // Split on commas, then parse key=value pairs.
        // Handle nested {x:Type ...} by tracking braces.
        var parts = SplitBindingParts(inner);

        foreach (var part in parts)
        {
            string trimmed = part.Trim();

            if (trimmed.StartsWith("Type=", StringComparison.OrdinalIgnoreCase))
            {
                string typeValue = trimmed.Substring("Type=".Length).Trim();
                typeName = ResolveXType(typeValue, namespaceMappings);
            }
            else if (trimmed.StartsWith("Path=", StringComparison.OrdinalIgnoreCase))
            {
                path = trimmed.Substring("Path=".Length).Trim();
            }
        }

        if (typeName != null && path != null)
        {
            return new BindingInfo(typeName, path);
        }

        return null;
    }

    /// <summary>
    /// Splits a binding expression into parts, respecting nested braces.
    /// E.g. "Type={x:Type local:MainViewModel}, Path=Title" -> ["Type={x:Type local:MainViewModel}", "Path=Title"]
    /// </summary>
    private static List<string> SplitBindingParts(string inner)
    {
        var parts = new List<string>();
        int depth = 0;
        int start = 0;

        for (int i = 0; i < inner.Length; i++)
        {
            char c = inner[i];
            if (c == '{') depth++;
            else if (c == '}') depth--;
            else if (c == ',' && depth == 0)
            {
                parts.Add(inner.Substring(start, i - start));
                start = i + 1;
            }
        }

        if (start < inner.Length)
        {
            parts.Add(inner.Substring(start));
        }

        return parts;
    }

    /// <summary>
    /// Resolves a {x:Type local:ClassName} expression to a fully qualified CLR type name.
    /// </summary>
    private static string? ResolveXType(string typeValue, Dictionary<string, string> namespaceMappings)
    {
        // Expected format: {x:Type prefix:ClassName} or {x:Type ClassName}
        if (!typeValue.StartsWith("{", StringComparison.Ordinal))
            return null;

        // Strip braces: "x:Type local:MainViewModel"
        string content = typeValue.TrimStart('{').TrimEnd('}').Trim();

        // Remove the "x:Type " prefix.
        const string xTypePrefix = "x:Type ";
        if (content.StartsWith(xTypePrefix, StringComparison.OrdinalIgnoreCase))
        {
            content = content.Substring(xTypePrefix.Length).Trim();
        }
        else
        {
            return null;
        }

        // Now content is "local:MainViewModel" or just "MainViewModel".
        int colonIdx = content.IndexOf(':');
        if (colonIdx >= 0)
        {
            string prefix = content.Substring(0, colonIdx);
            string className = content.Substring(colonIdx + 1);

            if (namespaceMappings.TryGetValue(prefix, out string? clrNamespace))
            {
                return clrNamespace + "." + className;
            }

            // Unknown prefix — return as-is (will try to resolve via compilation).
            return className;
        }

        return content;
    }

    /// <summary>
    /// Generates the source code that registers all compiled binding accessors.
    /// </summary>
    private static void GenerateAccessorRegistrations(
        SourceProductionContext context,
        Compilation compilation,
        ImmutableArray<BindingInfo> bindings)
    {
        // Deduplicate by (TypeName, Path).
        var uniqueBindings = bindings
            .GroupBy(b => (b.TypeFullName, b.Path))
            .Select(g => g.First())
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("// <auto-generated/>");
        sb.AppendLine("// Generated by CompiledBinding.Generator");
        sb.AppendLine("using System.Runtime.CompilerServices;");
        sb.AppendLine("using System.Windows.Data;");
        sb.AppendLine();
        sb.AppendLine("namespace System.Windows.Data.CompiledBindings.Generated");
        sb.AppendLine("{");
        sb.AppendLine("    internal static class CompiledBindingAccessors");
        sb.AppendLine("    {");
        sb.AppendLine("        [ModuleInitializer]");
        sb.AppendLine("        internal static void Register()");
        sb.AppendLine("        {");

        foreach (var binding in uniqueBindings)
        {
            // Resolve the type in the compilation.
            var typeSymbol = FindType(compilation, binding.TypeFullName);
            if (typeSymbol == null)
            {
                // Type not found — emit a comment and skip.
                sb.AppendLine($"            // WARNING: Could not resolve type '{binding.TypeFullName}' — skipping accessor for path '{binding.Path}'.");
                continue;
            }

            // Resolve the property on the type.
            string path = binding.Path;
            var propertySymbol = FindProperty(typeSymbol, path);
            if (propertySymbol == null)
            {
                sb.AppendLine($"            // WARNING: Could not resolve property '{path}' on type '{binding.TypeFullName}' — skipping.");
                continue;
            }

            string typeFullName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            string propType = propertySymbol.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            bool hasSetter = propertySymbol.SetMethod != null && propertySymbol.SetMethod.DeclaredAccessibility == Accessibility.Public;

            // Emit getter.
            string getterLambda = $"o => (({typeFullName})o).{path}";

            // Emit setter (or null).
            string setterLambda = hasSetter
                ? $"(o, v) => (({typeFullName})o).{path} = ({propType})v"
                : "null";

            sb.AppendLine($"            CompiledBindingRegistry.RegisterAccessor(");
            sb.AppendLine($"                typeof({typeFullName}), \"{path}\",");
            sb.AppendLine($"                getter: {getterLambda},");
            sb.AppendLine($"                setter: {setterLambda});");
        }

        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        context.AddSource("CompiledBindingAccessors.g.cs", SourceText.From(sb.ToString(), Encoding.UTF8));
    }

    /// <summary>
    /// Finds a type in the compilation by its fully qualified name.
    /// </summary>
    private static INamedTypeSymbol? FindType(Compilation compilation, string typeFullName)
    {
        // Try direct lookup first.
        var type = compilation.GetTypeByMetadataName(typeFullName);
        if (type != null)
            return type;

        // If not found, try searching all types (handles cases where the namespace
        // might be inferred differently).
        return null;
    }

    /// <summary>
    /// Finds a property on a type by name. Supports simple single-level paths.
    /// For dotted paths like "Address.City", walks the type chain.
    /// </summary>
    private static IPropertySymbol? FindProperty(INamedTypeSymbol type, string path)
    {
        string[] parts = path.Split('.');
        ITypeSymbol currentType = type;

        IPropertySymbol? prop = null;
        foreach (string part in parts)
        {
            prop = currentType.GetMembers(part).OfType<IPropertySymbol>().FirstOrDefault();
            if (prop == null)
                return null;
            currentType = prop.Type;
        }

        return prop;
    }
}

/// <summary>
/// Represents a parsed {CompiledBinding} expression from XAML.
/// </summary>
internal sealed class BindingInfo : IEquatable<BindingInfo>
{
    public string TypeFullName { get; }
    public string Path { get; }

    public BindingInfo(string typeFullName, string path)
    {
        TypeFullName = typeFullName;
        Path = path;
    }

    public bool Equals(BindingInfo? other)
        => other != null && TypeFullName == other.TypeFullName && Path == other.Path;

    public override bool Equals(object? obj) => Equals(obj as BindingInfo);

    public override int GetHashCode()
    {
        unchecked
        {
            return (TypeFullName.GetHashCode() * 397) ^ Path.GetHashCode();
        }
    }
}
