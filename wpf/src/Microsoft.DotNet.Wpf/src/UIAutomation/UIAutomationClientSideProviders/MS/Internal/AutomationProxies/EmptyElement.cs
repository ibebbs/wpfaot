// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Implementation of an empty proxy provider

using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Automation.Provider;

namespace MS.Internal.AutomationProxies
{
    // Empty proxy provider
    internal class EmptyElement : IRawElementProviderSimple
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------

        #region Constructors
        protected EmptyElement()        
        {
        }
        #endregion Constructors

        //------------------------------------------------------
        //
        //  IRawElementProviderSimple
        //
        //------------------------------------------------------

        #region Interface IRawElementProviderSimple
        ProviderOptions IRawElementProviderSimple.get_ProviderOptions()
        {
            return ProviderOptions.ClientSideProvider;
        }

        unsafe int IRawElementProviderSimple.GetPatternProvider(int patternId, nint* retVal)
        {
            if (retVal != null)
                *retVal = 0;
            return 0; // S_OK
        }

        unsafe int IRawElementProviderSimple.GetPropertyValue(int propertyId, void* retVal)
        {
            SafeArrayHelper.WriteVariant(retVal, null);
            return 0; // S_OK
        }

        IRawElementProviderSimple IRawElementProviderSimple.get_HostRawElementProvider()
        {
            return null;
        }

        #endregion Interface IRawElementProviderSimple
    }


    // Empty GridItem cell implementation
    internal sealed class EmptyGridItem : EmptyElement,
        IRawElementProviderSimple,
        IGridItemProvider
    {
        #region Data
        private readonly int _row;
        private readonly int _column;
        private readonly int _rowSpan;
        private readonly int _columnSpan;
        private IRawElementProviderSimple _containingGrid;
        #endregion Data

        #region Constructor

        internal EmptyGridItem(int row, int column, IRawElementProviderSimple containingGrid)
        {
            _row = row;
            _column = column;
            _rowSpan = 1;
            _columnSpan = 1;
            _containingGrid = containingGrid;
        }

        #endregion Constructor

        #region IRawElementProviderSimple
        
        unsafe int IRawElementProviderSimple.GetPatternProvider(int patternId, nint* retVal)
        {
            object result = null;
            if (patternId == GridItemPattern.Pattern.Id)
            {
                result = this;
            }
            if (retVal != null)
                *retVal = result != null ? Marshal.GetIUnknownForObject(result) : 0;
            return 0; // S_OK
        }
       
        #endregion IRawElementProviderSimple

        #region IGridItemProvider

        int IGridItemProvider.get_Column()
        {
            return _column;
        }
        int IGridItemProvider.get_ColumnSpan()
        {
            return _columnSpan;
        }
        IRawElementProviderSimple IGridItemProvider.get_ContainingGrid()
        {
            return _containingGrid;
        }
        int IGridItemProvider.get_Row()
        {
            return _row;
        }
        int IGridItemProvider.get_RowSpan()
        {
            return _rowSpan;
        }

        #endregion IGridItemProvider
    }
}
