// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

//
//
//
// Description: Item Container pattern provider wrapper for WPF
//
//

using System.Windows.Threading;
using System.Windows.Automation.Provider;
using System.Windows.Automation.Peers;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Automation
{
    // Automation/WPF Wrapper class: Implements that UIAutomation I...Provider
    // interface, and calls through to a WPF AutomationPeer which implements the corresponding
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
    internal partial class ItemContainerProviderWrapper : MarshalByRefObject, IItemContainerProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------

        #region Constructors

        private ItemContainerProviderWrapper(AutomationPeer peer, IItemContainerProvider iface)
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface IItemContainerProvider
        //
        //------------------------------------------------------

        #region Interface IItemContainerProvider

        // Phase 11: [PreserveSig] with void* for VARIANT value and nint* for return (AOT-safe).
        public unsafe int FindItemByProperty(IRawElementProviderSimple startAfter, int propertyId, void* value, nint* retVal)
        {
            // Package args for dispatcher callback. The void* value pointer is passed through
            // as nint so it can be boxed/unboxed across the dispatcher boundary.
            object [] args = new object[]{startAfter, propertyId, (nint)value};
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(FindItemByPropertyInternal), args);
            return 0; // S_OK
        }

        #endregion Interface IItemContainerProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------

        #region Internal Methods

        internal static object Wrap(AutomationPeer peer, object iface)
        {
            return new ItemContainerProviderWrapper(peer, (IItemContainerProvider)iface);
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------

        #region Private Methods

        private unsafe object FindItemByPropertyInternal(object arg)
        {
            object[] args = (object[])arg;
            IRawElementProviderSimple startAfter = (IRawElementProviderSimple)args[0];
            int propertyId = (int)args[1];
            nint valuePtr = (nint)args[2];
            
            nint result = 0;
            _iface.FindItemByProperty(startAfter, propertyId, (void*)valuePtr, &result);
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
        private IItemContainerProvider _iface;

        #endregion Private Fields
    }
}
