// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Grid pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Exposes basic grid functionality: size and moving to specified cells.
    /// </summary>
    [GeneratedComInterface]
    [Guid("b17d6187-0907-464b-a168-0ef17a1572b1")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface IGridProvider
#else
    public partial interface IGridProvider
#endif
    {
        ///<summary>
        /// Obtain the IRawElementProviderSimple at an absolute position
        /// </summary>
        /// <param name="row">Row of cell to get</param>
        /// <param name="column">Column of cell to get</param>
        IRawElementProviderSimple GetItem(int row, int column); 

        /// <summary>
        /// number of rows in the grid
        /// </summary>
        int get_RowCount();

        /// <summary>
        /// number of columns in the grid
        /// </summary>
        int get_ColumnCount();
    }
}
