// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// Description: Static registry for compiled binding accessors.
//              Source generators populate this registry at app startup via [ModuleInitializer].
//              CompiledBindingExtension looks up accessors during BAML loading.
//

using System.Collections.Concurrent;

namespace System.Windows.Data
{
    /// <summary>
    /// Holds a getter/setter pair for a compiled binding accessor.
    /// </summary>
    public sealed class CompiledBindingAccessor
    {
        public CompiledBindingAccessor(Func<object, object> getter, Action<object, object> setter)
        {
            Getter = getter ?? throw new ArgumentNullException(nameof(getter));
            Setter = setter;
        }

        /// <summary>Gets the value from the source object.</summary>
        public Func<object, object> Getter { get; }

        /// <summary>Sets a value on the source object. Null for read-only bindings.</summary>
        public Action<object, object> Setter { get; }
    }

    /// <summary>
    /// Static registry of compiled binding accessors, keyed by (source type, property path).
    /// Source generators populate this via <see cref="RegisterAccessor"/> in a [ModuleInitializer] method
    /// that runs before Main() and before any XAML loading.
    /// </summary>
    public static class CompiledBindingRegistry
    {
        private static readonly ConcurrentDictionary<(Type, string), CompiledBindingAccessor> s_accessors = new();

        /// <summary>
        /// Registers a compiled accessor for the given source type and property path.
        /// Called by source-generated code at app startup.
        /// </summary>
        public static void RegisterAccessor(Type sourceType, string path, Func<object, object> getter, Action<object, object> setter = null)
        {
            ArgumentNullException.ThrowIfNull(sourceType);
            ArgumentNullException.ThrowIfNull(path);
            ArgumentNullException.ThrowIfNull(getter);

            s_accessors[(sourceType, path)] = new CompiledBindingAccessor(getter, setter);
        }

        /// <summary>
        /// Looks up a compiled accessor for the given source type and property path.
        /// Returns null if no accessor is registered.
        /// </summary>
        public static CompiledBindingAccessor GetAccessor(Type sourceType, string path)
        {
            s_accessors.TryGetValue((sourceType, path), out var accessor);
            return accessor;
        }
    }
}
