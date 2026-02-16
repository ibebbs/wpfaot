// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
// 
//
// Description: Range Value pattern provider wrapper for WCP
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
    internal partial class RangeValueProviderWrapper: MarshalByRefObject, IRangeValueProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------
 
        #region Constructors

        private RangeValueProviderWrapper( AutomationPeer peer, IRangeValueProvider iface )
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface IRangeValueProvider
        //
        //------------------------------------------------------
 
        #region Interface IRangeValueProvider

        public void SetValue( double val )
        {
            ElementUtil.Invoke( _peer, new DispatcherOperationCallback( SetValueInternal ), val );
        }

        public double get_Value()
        {
            return (double) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetValue ), null );
        }

        public bool get_IsReadOnly()
        {
            return (bool) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetIsReadOnly ), null );
        }

        public double get_Maximum()
        {
            return (double) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetMaximum ), null );
        }

        public double get_Minimum()
        {
            return (double) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetMinimum ), null );
        }

        public double get_LargeChange()
        {
            return (double) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetLargeChange ), null );
        }

        public double get_SmallChange()
        {
            return (double) ElementUtil.Invoke( _peer, new DispatcherOperationCallback( GetSmallChange ), null );
        }

        #endregion Interface IRangeValueProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------
 
        #region Internal Methods

        internal static object Wrap( AutomationPeer peer, object iface )
        {
            return new RangeValueProviderWrapper( peer, (IRangeValueProvider) iface );
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------
 
        #region Private Methods

        private object SetValueInternal( object arg )
        {
            _iface.SetValue( (double)arg );
            return null;
        }

        private object GetValue( object unused )
        {
            return _iface.get_Value();
        }

        private object GetIsReadOnly( object unused )
        {
            return _iface.get_IsReadOnly();
        }

        private object GetMaximum( object unused )
        {
            return _iface.get_Maximum();
        }

        private object GetMinimum( object unused )
        {
            return _iface.get_Minimum();
        }

        private object GetLargeChange( object unused )
        {
            return _iface.get_LargeChange();
        }

        private object GetSmallChange( object unused )
        {
            return _iface.get_SmallChange();
        }

        #endregion Private Methods


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------
 
        #region Private Fields

        private AutomationPeer _peer;
        private IRangeValueProvider _iface;

        #endregion Private Fields
    }
}
