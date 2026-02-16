// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Table Item pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Used to expose grid items with header information.
    /// </summary>
    [GeneratedComInterface]
    [Guid("b9734fa6-771f-4d78-9c90-2517999349cd")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface ITableItemProvider : IGridItemProvider
#else
    public partial interface ITableItemProvider : IGridItemProvider
#endif
    {
        /// <summary>Collection of all row headers for this cell</summary>
        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        [PreserveSig]
        unsafe int GetRowHeaderItems(nint* retVal);

        /// <summary>Collection of all column headers for this cell.
        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).</summary>
        [PreserveSig]
        unsafe int GetColumnHeaderItems(nint* retVal);
    }
}
