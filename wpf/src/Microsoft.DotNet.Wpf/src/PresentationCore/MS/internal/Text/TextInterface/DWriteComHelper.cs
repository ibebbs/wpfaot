// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: Shared helper for getting COM interface pointers via source-generated COM wrappers.
// Replaces Marshal.GetComInterfaceForObject with the AOT-compatible equivalent:
// StrategyBasedComWrappers + QueryInterface.

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// Helper class for obtaining COM interface pointers from managed objects annotated with
    /// [GeneratedComClass]. This is the AOT-compatible replacement for Marshal.GetComInterfaceForObject.
    /// </summary>
    internal static class DWriteComHelper
    {
        private static readonly StrategyBasedComWrappers s_comWrappers = new StrategyBasedComWrappers();

        /// <summary>
        /// Gets a COM interface pointer for the specified managed object.
        /// Uses StrategyBasedComWrappers to create a CCW, then QueryInterfaces for the specific
        /// interface to ensure the caller receives a pointer to the correct vtable.
        /// The caller must call Marshal.Release on the returned pointer when done.
        /// </summary>
        internal static IntPtr GetComInterfaceForObject<TInterface>(object obj) where TInterface : class
        {
            // Get the COM callable wrapper from the source-generated ComWrappers.
            // This returns a pointer that supports QI for all [GeneratedComInterface]
            // interfaces the class implements via [GeneratedComClass].
            IntPtr pUnknown = s_comWrappers.GetOrCreateComInterfaceForObject(obj, CreateComInterfaceFlags.None);

            // QueryInterface for the specific interface so the caller gets the correct vtable pointer.
            Guid iid = typeof(TInterface).GUID;
            int hr = Marshal.QueryInterface(pUnknown, in iid, out IntPtr pInterface);
            Marshal.Release(pUnknown);

            if (hr != 0)
            {
                Marshal.ThrowExceptionForHR(hr);
            }

            return pInterface;
        }
    }
}
