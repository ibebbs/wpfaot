// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Table pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Identifies a grid that has header information.
    /// </summary>
    [GeneratedComInterface]
    [Guid("9c860395-97b3-490a-b52a-858cc22af166")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface ITableProvider : IGridProvider
#else
    public partial interface ITableProvider : IGridProvider
#endif
    {
        /// <summary>Collection of all row headers for this table</summary>
        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        [PreserveSig]
        unsafe int GetRowHeaders(nint* retVal);

        /// <summary>Collection of all column headers for this table.
        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).</summary>
        [PreserveSig]
        unsafe int GetColumnHeaders(nint* retVal);

        /// <summary>Indicates if the data is best presented by row or column</summary>
        RowOrColumnMajor get_RowOrColumnMajor();
    }
}
