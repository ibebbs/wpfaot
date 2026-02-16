// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// Description: CompiledBindingExtension - a XAML markup extension that creates
//              AOT-safe data bindings using pre-registered compiled accessors.
//              Used as {CompiledBinding Type={x:Type local:VM}, Path=Prop}.
//

using System.Windows.Markup;

namespace System.Windows.Data
{
    /// <summary>
    /// A XAML markup extension that creates AOT-safe compiled bindings.
    /// Unlike <see cref="Binding"/>, this extension uses pre-registered compiled accessor
    /// delegates (no runtime reflection) to read/write source properties.
    /// </summary>
    /// <remarks>
    /// Usage:
    /// <code>
    /// &lt;TextBlock Text="{CompiledBinding Type={x:Type local:MainViewModel}, Path=Title}" /&gt;
    /// </code>
    ///
    /// The source generator registers accessor delegates for each (Type, Path) combination
    /// via <see cref="CompiledBindingRegistry.RegisterAccessor"/> in a [ModuleInitializer].
    /// During BAML loading, this extension's <see cref="ProvideValue"/> method looks up
    /// the accessor and creates a <see cref="CompiledBindingInstance"/> to manage the binding.
    /// </remarks>
    [MarkupExtensionReturnType(typeof(object))]
    public class CompiledBindingExtension : MarkupExtension
    {
        /// <summary>
        /// Initializes a new instance of <see cref="CompiledBindingExtension"/>.
        /// </summary>
        public CompiledBindingExtension()
        {
        }

        /// <summary>
        /// Initializes a new instance with the specified property path.
        /// </summary>
        public CompiledBindingExtension(string path)
        {
            Path = path;
        }

        /// <summary>
        /// The source type to bind to. Specified in XAML as <c>Type={x:Type local:MyViewModel}</c>.
        /// </summary>
        public Type Type { get; set; }

        /// <summary>
        /// The property path on the source type. E.g. "Title" or "Address.City".
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// The binding mode. Default is <see cref="BindingMode.OneWay"/>.
        /// </summary>
        public BindingMode Mode { get; set; } = BindingMode.OneWay;

        /// <summary>
        /// When to update the source in TwoWay mode.
        /// Default is <see cref="UpdateSourceTrigger.PropertyChanged"/>.
        /// </summary>
        public UpdateSourceTrigger UpdateSourceTrigger { get; set; } = UpdateSourceTrigger.PropertyChanged;

        /// <summary>
        /// An optional value converter.
        /// </summary>
        public IValueConverter Converter { get; set; }

        /// <summary>
        /// An optional converter parameter.
        /// </summary>
        public object ConverterParameter { get; set; }

        /// <summary>
        /// Called during BAML loading. Looks up the compiled accessor from the registry,
        /// creates a <see cref="CompiledBindingInstance"/>, and returns the current value
        /// (or <see cref="DependencyProperty.UnsetValue"/> if DataContext is not yet available).
        /// </summary>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (Type == null)
            {
                throw new InvalidOperationException(
                    "CompiledBinding requires a Type. Usage: {CompiledBinding Type={x:Type local:MyViewModel}, Path=Title}");
            }

            if (string.IsNullOrEmpty(Path))
            {
                throw new InvalidOperationException(
                    "CompiledBinding requires a Path. Usage: {CompiledBinding Type={x:Type local:MyViewModel}, Path=Title}");
            }

            CompiledBindingAccessor accessor = CompiledBindingRegistry.GetAccessor(Type, Path);
            if (accessor == null)
            {
                // No compiled accessor registered. This means the source generator didn't produce one.
                // Fall back to returning UnsetValue — the property keeps its default.
                return DependencyProperty.UnsetValue;
            }

            // Get the target object and property from the XAML service provider.
            IProvideValueTarget pvt = serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;
            if (pvt == null ||
                !(pvt.TargetObject is FrameworkElement) ||
                !(pvt.TargetProperty is DependencyProperty))
            {
                // If we can't get the target (e.g. inside a template), return UnsetValue.
                // Template scenarios may need further work in a future iteration.
                return DependencyProperty.UnsetValue;
            }

            FrameworkElement targetElement = (FrameworkElement)pvt.TargetObject;
            DependencyProperty targetProperty = (DependencyProperty)pvt.TargetProperty;

            // Create the binding instance that manages the lifecycle.
            var binding = new CompiledBindingInstance(
                targetElement,
                targetProperty,
                Type,
                Path,
                Mode,
                accessor);

            // Try to attach now (DataContext may already be set).
            object dataContext = targetElement.DataContext;
            if (binding.TryAttach(dataContext))
            {
                // Return the current value so BAML sets it immediately.
                return accessor.Getter(dataContext);
            }

            // DataContext not yet set — the binding will activate when DataContextChanged fires.
            return DependencyProperty.UnsetValue;
        }
    }
}
