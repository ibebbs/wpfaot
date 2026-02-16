// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// 
//
// Description: Table pattern provider wrapper for WCP
//
//

using System.Windows.Threading;
using System.Windows.Automation;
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
    internal partial class TableProviderWrapper: MarshalByRefObject, ITableProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------
 
        #region Constructors

        private TableProviderWrapper( AutomationPeer peer, ITableProvider iface )
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface ITableProvider
        //
        //------------------------------------------------------
 
        #region Interface ITableProvider

        public IRawElementProviderSimple GetItem(int row, int column)
        {
            return (IRawElementProviderSimple) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetItem ), new int [ ] { row, column } );
        } 

        public int get_RowCount()
        {
            return (int) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetRowCount ), null );
        }

        public int get_ColumnCount()
        {
            return (int) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetColumnCount ), null );
        }
        
        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetRowHeaders(nint* retVal)
        {
            *retVal = (nint) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetRowHeadersInternal ), null );
            return 0; // S_OK
        }

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetColumnHeaders(nint* retVal)
        {
            *retVal = (nint) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetColumnHeadersInternal ), null );
            return 0; // S_OK
        }

        public RowOrColumnMajor get_RowOrColumnMajor()
        {
            return (RowOrColumnMajor) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetRowOrColumnMajor ), null );
        }

        #endregion Interface ITableProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------
 
        #region Internal Methods

        internal static object Wrap( AutomationPeer peer, object iface )
        {
            return new TableProviderWrapper( peer, (ITableProvider) iface );
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------
 
        #region Private Methods

        private object GetItem( object arg )
        {
            int [ ] coords = (int [ ]) arg;
            return _iface.GetItem( coords[ 0 ], coords[ 1 ] );
        } 

        private object GetRowCount( object unused )
        {
            return _iface.get_RowCount();
        }

        private object GetColumnCount( object unused )
        {
            return _iface.get_ColumnCount();
        }

        private unsafe object GetRowHeadersInternal( object unused )
        {
            nint result = 0;
            _iface.GetRowHeaders(&result);
            return result;
        }

        private unsafe object GetColumnHeadersInternal( object unused )
        {
            nint result = 0;
            _iface.GetColumnHeaders(&result);
            return result;
        }

        private object GetRowOrColumnMajor( object unused )
        {
            return _iface.get_RowOrColumnMajor();
        }

        #endregion Private Methods


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------
 
        #region Private Fields

        private AutomationPeer _peer;
        private ITableProvider _iface;

        #endregion Private Fields
    }
}
