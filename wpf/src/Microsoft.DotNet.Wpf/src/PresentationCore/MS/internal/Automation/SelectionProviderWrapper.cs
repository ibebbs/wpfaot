// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// 
//
// Description: Selection pattern provider wrapper for WCP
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
    internal partial class SelectionProviderWrapper: MarshalByRefObject, ISelectionProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------
 
        #region Constructors

        private SelectionProviderWrapper( AutomationPeer peer, ISelectionProvider iface )
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface ISelectionProvider
        //
        //------------------------------------------------------
 
        #region Interface ISelectionProvider

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetSelection(nint* retVal)
        {
            *retVal = (nint) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetSelectionInternal ), null );
            return 0; // S_OK
        }

        public bool get_CanSelectMultiple()
        {
            return (bool) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetCanSelectMultiple ), null );
        }

        public bool get_IsSelectionRequired()
        {
            return (bool) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetIsSelectionRequired ), null );
        }

        #endregion Interface ISelectionProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------
 
        #region Internal Methods

        internal static object Wrap( AutomationPeer peer, object iface )
        {
            return new SelectionProviderWrapper( peer, (ISelectionProvider) iface );
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------
 
        #region Private Methods

        private unsafe object GetSelectionInternal( object unused )
        {
            nint result = 0;
            _iface.GetSelection(&result);
            return result;
        }

        private object GetCanSelectMultiple( object unused )
        {
            return _iface.get_CanSelectMultiple();
        }

        private object GetIsSelectionRequired( object unused )
        {
            return _iface.get_IsSelectionRequired();
        }

        #endregion Private Methods


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------
 
        #region Private Fields

        private AutomationPeer _peer;
        private ISelectionProvider _iface;

        #endregion Private Fields
    }
}
