// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// Description: Manages the lifecycle of a single compiled binding.
//              Tracks DataContext changes on the target FrameworkElement,
//              subscribes to INotifyPropertyChanged on the source,
//              and transfers values via compiled accessor delegates.
//

using System.ComponentModel;

namespace System.Windows.Data
{
    /// <summary>
    /// Manages a single compiled binding instance between a source property and a target DependencyProperty.
    /// Created by <see cref="CompiledBindingExtension"/> during BAML loading.
    /// </summary>
    internal sealed class CompiledBindingInstance
    {
        private readonly FrameworkElement _targetElement;
        private readonly DependencyProperty _targetProperty;
        private readonly Type _sourceType;
        private readonly string _path;
        private readonly string _propertyName;
        private readonly BindingMode _mode;
        private readonly CompiledBindingAccessor _accessor;

        private object _currentSource;
        private bool _isUpdating; // Prevents re-entrant updates in TwoWay mode.

        public CompiledBindingInstance(
            FrameworkElement targetElement,
            DependencyProperty targetProperty,
            Type sourceType,
            string path,
            BindingMode mode,
            CompiledBindingAccessor accessor)
        {
            _targetElement = targetElement;
            _targetProperty = targetProperty;
            _sourceType = sourceType;
            _path = path;
            _mode = mode;
            _accessor = accessor;

            // Extract the leaf property name from the path for INPC filtering.
            // For simple paths like "Title", this is just "Title".
            // For dotted paths like "Address.City", this is "City".
            int lastDot = path.LastIndexOf('.');
            _propertyName = lastDot >= 0 ? path.Substring(lastDot + 1) : path;

            // Subscribe to DataContext changes so we re-wire when the source changes.
            _targetElement.DataContextChanged += OnDataContextChanged;

            // For TwoWay, subscribe to target property changes via DependencyPropertyDescriptor.
            if (_mode == BindingMode.TwoWay)
            {
                var dpd = DependencyPropertyDescriptor.FromProperty(_targetProperty, _targetElement.GetType());
                if (dpd != null)
                {
                    dpd.AddValueChanged(_targetElement, OnTargetPropertyChanged);
                }
            }
        }

        /// <summary>
        /// Attempts to attach to the given DataContext. Returns true if the source matched and
        /// the current value was successfully read.
        /// </summary>
        public bool TryAttach(object dataContext)
        {
            DetachSource();

            if (dataContext == null || !_sourceType.IsInstanceOfType(dataContext))
            {
                return false;
            }

            _currentSource = dataContext;

            // Subscribe to INotifyPropertyChanged if the mode is not OneTime.
            if (_mode != BindingMode.OneTime && dataContext is INotifyPropertyChanged inpc)
            {
                inpc.PropertyChanged += OnSourcePropertyChanged;
            }

            // Push the initial value.
            UpdateTarget();
            return true;
        }

        /// <summary>
        /// Reads the source value and pushes it to the target DP.
        /// </summary>
        private void UpdateTarget()
        {
            if (_currentSource == null || _isUpdating)
            {
                return;
            }

            try
            {
                _isUpdating = true;
                object value = _accessor.Getter(_currentSource);
                _targetElement.SetValue(_targetProperty, value);
            }
            finally
            {
                _isUpdating = false;
            }
        }

        /// <summary>
        /// Reads the target DP value and pushes it back to the source (TwoWay only).
        /// </summary>
        private void UpdateSource()
        {
            if (_currentSource == null || _accessor.Setter == null || _isUpdating)
            {
                return;
            }

            try
            {
                _isUpdating = true;
                object value = _targetElement.GetValue(_targetProperty);
                _accessor.Setter(_currentSource, value);
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void DetachSource()
        {
            if (_currentSource is INotifyPropertyChanged oldInpc)
            {
                oldInpc.PropertyChanged -= OnSourcePropertyChanged;
            }
            _currentSource = null;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            TryAttach(e.NewValue);
        }

        private void OnSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Update if the changed property matches our path's leaf property,
            // or if PropertyName is null/empty (meaning all properties changed).
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == _propertyName)
            {
                // Marshal to the UI thread if needed.
                if (_targetElement.Dispatcher.CheckAccess())
                {
                    UpdateTarget();
                }
                else
                {
                    _targetElement.Dispatcher.BeginInvoke(new Action(UpdateTarget));
                }
            }
        }

        private void OnTargetPropertyChanged(object sender, EventArgs e)
        {
            if (_mode == BindingMode.TwoWay)
            {
                UpdateSource();
            }
        }
    }
}
