// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Root provider interface for n-level UI
// Phase 11/Stage 6: Does not inherit from IRawElementProviderFragment in C# because
// (a) SYSLIB1230 cross-assembly base interface issue and (b) in native COM,
// IRawElementProviderFragmentRoot : IUnknown. UIA QIs for each interface separately.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;


namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// The root element in a fragment of UI must support this interface. Other
    /// elements in the same fragment need to support the IRawElementProviderFragment
    /// interface.
    /// </summary>
    [GeneratedComInterface]
    [Guid("620ce2a5-ab8f-40a9-86cb-de3c75599b58")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal unsafe partial interface IRawElementProviderFragmentRoot
#else
    public unsafe partial interface IRawElementProviderFragmentRoot
#endif
    {
        // COM vtable slots 3-4 (after IUnknown slots 0-2).
        // In native COM, IRawElementProviderFragmentRoot : IUnknown — it does NOT
        // inherit from IRawElementProviderFragment or IRawElementProviderSimple.

        /// <summary>
        /// Return the child element at the specified point, if one exists,
        /// otherwise return this element if the point is on this element,
        /// otherwise return null.
        /// </summary>
        /// <param name="x">x coordinate of point to check</param>
        /// <param name="y">y coordinate of point to check</param>
        /// <returns>Return the child element at the specified point, if one exists,
        /// otherwise return this element if the point is on this element,
        /// otherwise return null.
        /// </returns>
        IRawElementProviderFragment ElementProviderFromPoint( double x, double y );

        /// <summary>
        /// Return the element in this fragment which has the keyboard focus,
        /// </summary>
        /// <returns>Return the element in this fragment which has the keyboard focus,
        /// if any; otherwise return null.</returns>
        IRawElementProviderFragment GetFocus();
    }
}
