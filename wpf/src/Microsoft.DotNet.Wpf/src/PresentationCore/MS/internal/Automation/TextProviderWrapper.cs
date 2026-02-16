// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Text pattern provider wrapper for WCP

using System.Windows.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Provider;
using System.Windows.Automation.Peers;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Automation
{
    // see comment on InvokeProviderWrapper class for explanation of purpose and organization of these wrapper classes.
    [GeneratedComClass]
    internal partial class TextProviderWrapper : MarshalByRefObject, ITextProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------
 
        #region Constructors

        private TextProviderWrapper( AutomationPeer peer, ITextProvider iface )
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface ITextProvider
        //
        //------------------------------------------------------
 
        #region Interface ITextProvider

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetSelection(nint* retVal)
        {
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetSelectionInternal), null);
            return 0; // S_OK
        }

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetVisibleRanges(nint* retVal)
        {
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetVisibleRangesInternal), null);
            return 0; // S_OK
        }

        public ITextRangeProvider RangeFromChild(IRawElementProviderSimple childElement)
        {
            if (!(childElement is ElementProxy))
            {
                throw new ArgumentException(SR.Format(SR.TextProvider_InvalidChild, "childElement"));
            }

            return (ITextRangeProvider)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(RangeFromChild), childElement);
        }

        // Phase 11: [PreserveSig] with raw doubles for Point and nint* for return (AOT-safe).
        public unsafe int RangeFromPoint(double screenLocationX, double screenLocationY, nint* retVal)
        {
            object[] args = new object[] { screenLocationX, screenLocationY };
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(RangeFromPointInternal), args);
            return 0; // S_OK
        }

        public ITextRangeProvider get_DocumentRange()
        {
            return (ITextRangeProvider)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetDocumentRange), null);
        }

        public SupportedTextSelection get_SupportedTextSelection()
        {
            return (SupportedTextSelection)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetSupportedTextSelection), null);
        }

        #endregion Interface ITextProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------
 
        #region Internal Methods

        internal static object Wrap( AutomationPeer peer, object iface )
        {
            return new TextProviderWrapper( peer, (ITextProvider) iface );
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------
 
        #region Private Methods

        // Phase 11: Delegates to peer's [PreserveSig] method.
        // TODO: TextRangeProviderWrapper wrapping of returned ranges needs to be
        // handled at a different layer (internal managed interface) for correctness.
        private unsafe object GetSelectionInternal(object unused)
        {
            nint result = 0;
            _iface.GetSelection(&result);
            return result;
        }

        private unsafe object GetVisibleRangesInternal(object unused)
        {
            nint result = 0;
            _iface.GetVisibleRanges(&result);
            return result;
        }

        private object RangeFromChild(object arg)
        {
            IRawElementProviderSimple childElement = (IRawElementProviderSimple)arg;
            return TextRangeProviderWrapper.WrapArgument( _iface.RangeFromChild(childElement), _peer );
        }

        private unsafe object RangeFromPointInternal(object arg)
        {
            object[] args = (object[])arg;
            double x = (double)args[0];
            double y = (double)args[1];
            nint result = 0;
            _iface.RangeFromPoint(x, y, &result);
            return result;
        }

        private object GetDocumentRange(object unused)
        {
            return TextRangeProviderWrapper.WrapArgument( _iface.get_DocumentRange(), _peer );
        }

        private object GetSupportedTextSelection(object unused)
        {
            return _iface.get_SupportedTextSelection();
        }

        #endregion Private Methods

        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------
 
        #region Private Fields

        private AutomationPeer _peer;
        private ITextProvider _iface;

        #endregion Private Fields
    }
}
