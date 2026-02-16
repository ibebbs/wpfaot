// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Basic Provider-side interface for 1-level UI

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;


namespace System.Windows.Automation.Provider
{


    /// <summary>
    /// Indicates the type of provider this is, for example, whether it is a client-side
    /// or server-side provider.
    /// </summary>
    [Flags]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal enum ProviderOptions
#else
    public enum ProviderOptions
#endif
    {
        /// <summary>Indicates that this is a client-side provider</summary>
        ClientSideProvider      = 0x0001,
        /// <summary>Indicates that this is a server-side provider</summary>
        ServerSideProvider      = 0x0002,
        /// <summary>Indicates that this is a non-client-area provider</summary>
        NonClientAreaProvider   = 0x0004,
        /// <summary>Indicates that this is an override provider</summary>
        OverrideProvider        = 0x0008,

        /// <summary>Indicates that this provider handles its own focus, and does not want
        /// UIA to set focus to the nearest HWND on its behalf when AutomationElement.SetFocus
        /// is used. This option is typically used by providers for HWNDs that appear to take
        /// focus without actually receiving actual Win32 focus, such as menus and dropdowns</summary>
        ProviderOwnsSetFocus    = 0x0010,

        /// <summary>Indicates that this provider expects to be called according to COM threading rules:
        /// if the provider is in a Single-Threaded Apartment, it will be called only on the apartment
        /// thread. Only Server-side providers can use this option.</summary>
        UseComThreading         = 0x0020

    }

    /// <summary>
    /// UIAutomation provider interface, implemented by providers that want to expose
    /// properties for a single element. To expose properties and structure for more than
    /// a single element, see the derived IRawElementProviderFragment interface.
    /// Phase 11: [GeneratedComInterface] for AOT-compatible COM interop.
    /// GetPatternProvider and GetPropertyValue use [PreserveSig] with raw pointers
    /// because 'object' (VARIANT / IUnknown) is not supported by [GeneratedComInterface].
    /// </summary>
    [GeneratedComInterface]
    [Guid("d6dd68d1-86fd-4332-8666-9abedea2d24c")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal unsafe partial interface IRawElementProviderSimple
#else
    public unsafe partial interface IRawElementProviderSimple
#endif
    {
        /// <summary>
        /// Indicates the type of provider this is, for example, whether it is a client-side
        /// or server-side provider.
        /// </summary>
        ProviderOptions get_ProviderOptions();

        /// <summary>
        /// Get a pattern interface from this object.
        /// Native signature: HRESULT GetPatternProvider([in] int patternId, [out,retval] IUnknown** pRetVal).
        /// Phase 11: [PreserveSig] with nint* for IUnknown** (AOT-safe, no built-in COM marshaling).
        /// </summary>
        [PreserveSig]
        int GetPatternProvider(int patternId, nint* retVal);

        /// <summary>
        /// Request value of specified property from an element.
        /// Native signature: HRESULT GetPropertyValue([in] int propertyId, [out,retval] VARIANT* pRetVal).
        /// Phase 11: [PreserveSig] with void* for VARIANT* (AOT-safe, no built-in COM marshaling).
        /// </summary>
        [PreserveSig]
        int GetPropertyValue(int propertyId, void* retVal);

        /// <summary>
        /// Returns a base provider for this element.
        ///
        /// Typically only used by elements that correspond directly to a Win32 Window Handle,
        /// in which case the implementation returns AutomationInteropProvider.BaseElementFromHandle( hwnd ).
        /// </summary>
        IRawElementProviderSimple get_HostRawElementProvider();
    }
}
