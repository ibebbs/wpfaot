// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Dock pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Expose an element's ability to change its dock state at run time.
    /// </summary>
    [GeneratedComInterface]
    [Guid("159bc72c-4ad3-485e-9637-d7052edf0146")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface IDockProvider
#else
    public partial interface IDockProvider
#endif
    {
        /// <summary>
        /// Moves the window to be docked at the requested location.
        /// </summary>
        void SetDockPosition( DockPosition dockPosition);

        /// <summary>Is the DockPosition Top, Left, Right, Bottom, Fill, or None?</summary>
        DockPosition get_DockPosition();

    }
}
