// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// 
//
// Description: Table Item pattern provider wrapper for WCP
//
//

using System.Windows.Threading;
using System.Windows.Automation.Provider;
using System.Windows.Automation.Peers;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Automation
{
    // Automation/WCP Wrapper class: Implements that UIAutomation I...Provider
    // interface, and calls through to a WCP AutomationPeer which implements the corresponding
    // I...Provider inteface. Marshalls the call from the RPC thread onto the
    // target AutomationPeer's context.
    //
    // Class has two major parts to it:
    // * Implementation of the I...Provider, which uses Dispatcher.Invoke
    //   to call a private method (lives in second half of the class) via a delegate,
    //   if necessary, packages any params into an object param. Return type of Invoke
    //   must be cast from object to appropriate type.
    // * private methods - one for each interface entry point - which get called back
    //   on the right context. These call through to the peer that's actually
    //   implenting the I...Provider version of the interface. 
    [GeneratedComClass]
    internal partial class TableItemProviderWrapper: MarshalByRefObject, ITableItemProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------
 
        #region Constructors

        private TableItemProviderWrapper( AutomationPeer peer, ITableItemProvider iface )
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface ITableItemProvider
        //
        //------------------------------------------------------
 
        #region Interface ITableItemProvider

        public int get_Row()
        {
            return (int) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetRow ), null );
        }

        public int get_Column()
        {
            return (int) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetColumn ), null );
        }

        public int get_RowSpan()
        {
            return (int) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetRowSpan ), null );
        }

        public int get_ColumnSpan()
        {
            return (int) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetColumnSpan ), null );
        }

        public IRawElementProviderSimple get_ContainingGrid()
        {
            return (IRawElementProviderSimple) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetContainingGrid ), null );
        }

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetRowHeaderItems(nint* retVal)
        {
            *retVal = (nint) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetRowHeaderItemsInternal ), null );
            return 0; // S_OK
        }

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetColumnHeaderItems(nint* retVal)
        {
            *retVal = (nint) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetColumnHeaderItemsInternal ), null );
            return 0; // S_OK
        }

        #endregion Interface ITableItemProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------
 
        #region Internal Methods

        internal static object Wrap( AutomationPeer peer, object iface )
        {
            return new TableItemProviderWrapper( peer, (ITableItemProvider) iface );
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------
 
        #region Private Methods

        private object GetRow( object unused )
        {
            return _iface.get_Row();
        }

        private object GetColumn( object unused )
        {
            return _iface.get_Column();
        }

        private object GetRowSpan( object unused )
        {
            return _iface.get_RowSpan();
        }

        private object GetColumnSpan( object unused )
        {
            return _iface.get_ColumnSpan();
        }

        private object GetContainingGrid( object unused )
        {
            return _iface.get_ContainingGrid();
        }

        private unsafe object GetRowHeaderItemsInternal( object unused )
        {
            nint result = 0;
            _iface.GetRowHeaderItems(&result);
            return result;
        }

        private unsafe object GetColumnHeaderItemsInternal( object unused )
        {
            nint result = 0;
            _iface.GetColumnHeaderItems(&result);
            return result;
        }

        #endregion Private Methods


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------
 
        #region Private Fields

        private AutomationPeer _peer;
        private ITableItemProvider _iface;

        #endregion Private Fields
    }
}
