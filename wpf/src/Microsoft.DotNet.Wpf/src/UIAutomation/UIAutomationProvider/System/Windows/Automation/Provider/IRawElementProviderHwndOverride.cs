// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Provider interface that allows for overriding HWND-based UI
// Phase 11/Stage 6: Does not inherit from IRawElementProviderSimple in C# because
// in native COM, IRawElementProviderHwndOverride : IUnknown.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;


namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Implemented by providers which want to provide information about or want to
    /// reposition contained HWND-based elements.
    /// </summary>
    [GeneratedComInterface]
    [Guid("1d5df27c-8947-4425-b8d9-79787bb460b8")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal unsafe partial interface IRawElementProviderHwndOverride
#else
    public unsafe partial interface IRawElementProviderHwndOverride
#endif
    {
        // COM vtable slot 3 (after IUnknown slots 0-2).
        // In native COM, IRawElementProviderHwndOverride : IUnknown.

        /// <summary>
        /// Request a provider for the specified component. The returned provider can supply additional
        /// properties or override properties of the specified component.
        /// </summary>
        /// <param name="hwnd">The window handle of the component</param>
        /// <returns>Return the provider for the specified component, or null if the component is not being overridden</returns>
        IRawElementProviderSimple GetOverrideProviderForHwnd( IntPtr hwnd );
    }
}
