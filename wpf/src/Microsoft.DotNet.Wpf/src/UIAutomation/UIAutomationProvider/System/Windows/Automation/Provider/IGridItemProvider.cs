// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Grid Item pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Represents an item that is within a grid.  Has no methods, only properties.
    /// </summary>
    [GeneratedComInterface]
    [Guid("d02541f1-fb81-4d64-ae32-f520f8a6dbd1")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface IGridItemProvider
#else
    public partial interface IGridItemProvider
#endif
    {
        /// <summary>
        /// the row number of the element.  This is zero based.
        /// </summary>
        int get_Row();

        /// <summary>
        /// the column number of the element.  This is zero based.
        /// </summary>
        int get_Column();

        /// <summary>
        /// count of how many rows the element spans
        /// -- non merged cells should always return 1
        /// </summary>
        int get_RowSpan();

        /// <summary>
        /// count of how many columns the element spans
        /// -- non merged cells should always return 1
        ///</summary>
        int get_ColumnSpan();

        /// <summary>
        /// The logical element that supports the GripPattern for this Item
        ///</summary>
        IRawElementProviderSimple get_ContainingGrid();
    }
}
