// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Provider side interface for n-level UI
// Phase 11/Stage 6: Does not inherit from IRawElementProviderSimple in C# because
// (a) SYSLIB1230 cross-assembly base interface issue and (b) in native COM,
// IRawElementProviderFragment : IUnknown (NOT : IRawElementProviderSimple).
// UIA QueryInterfaces for each provider interface separately.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;


namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Directions for navigation the UIAutomation tree
    /// </summary>
    [ComVisible(true)]
    [Guid("670c3006-bf4c-428b-8534-e1848f645122")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal enum NavigateDirection
#else
    public enum NavigateDirection
#endif
    {
        /// <summary>Navigate to parent</summary>
        Parent,
        /// <summary>Navigate to next sibling</summary>
        NextSibling,
        /// <summary>Navigate to previous sibling</summary>
        PreviousSibling,
        /// <summary>Navigate to first child</summary>
        FirstChild,
        /// <summary>Navigate to last child</summary>
        LastChild,
    }

    /// <summary>
    /// Implemented by providers to expose elements that are part of
    /// a structure more than one level deep. For simple one-level
    /// structures which have no children, IRawElementProviderSimple
    /// can be used instead.
    /// 
    /// The root node of the fragment must support the IRawElementProviderFragmentRoot
    /// interface, which is derived from this, and has some additional methods.
    /// </summary>
    [GeneratedComInterface]
    [Guid("f7063da8-8359-439c-9297-bbc5299a7d87")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal unsafe partial interface IRawElementProviderFragment
#else
    public unsafe partial interface IRawElementProviderFragment
#endif
    {
        // COM vtable slots 3-8 (after IUnknown slots 0-2).
        // In native COM, IRawElementProviderFragment : IUnknown — it does NOT
        // inherit from IRawElementProviderSimple. UIA QIs for each separately.

        /// <summary>
        /// Request to return the element in the specified direction
        /// </summary>
        /// <param name="direction">Indicates the direction in which to navigate</param>
        /// <returns>Returns the element in the specified direction</returns>
        IRawElementProviderFragment Navigate(NavigateDirection direction);


        /// <summary>
        /// Gets the runtime ID of an elemenent. This should be unique
        /// among elements on a desktop.
        /// </summary>
        /// <remarks>
        /// Proxy implementations should return null for the top-level proxy which
        /// correpsonds to the HWND; and should return an array which starts
        /// with AutomationInteropProvider.AppendRuntimeId, followed by values
        /// which are then unique within that proxy's HWNDs.
        /// </remarks>
        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        [PreserveSig]
        int GetRuntimeId(nint* retVal);

        /// <summary>
        /// Return a bounding rectangle of this element, or Rect.Empty if this element is not visible
        /// </summary>
        /// Phase 11: [PreserveSig] with void* for Rect return (AOT-safe, Rect can't be auto-marshalled).
        [PreserveSig]
        int get_BoundingRectangle(void* retVal);

        /// <summary>
        /// If this UI is capable of hosting other UI that also supports UIAutomation, and
        /// the subtree rooted at this element contains such hosted UI fragments, this should return
        /// an array of those fragments.
        /// 
        /// If this UI does not host other UI, it may return null.
        /// </summary>
        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        [PreserveSig]
        int GetEmbeddedFragmentRoots(nint* retVal);
        
        /// <summary>
        /// Request that focus is set to this item.
        /// The UIAutomation framework will ensure that the UI hosting this fragment is already
        /// focused before calling this method, so this method should only update its internal
        /// focus state; it should not attempt to give its own HWND the focus, for example.
        /// </summary>
        void SetFocus();

        /// <summary>
        /// Return the element that is the root node of this fragment of UI.
        /// </summary>
        IRawElementProviderFragmentRoot get_FragmentRoot();
    }
}
