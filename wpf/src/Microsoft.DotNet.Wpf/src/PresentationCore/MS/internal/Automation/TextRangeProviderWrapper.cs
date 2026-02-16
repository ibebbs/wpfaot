// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: TextRange provider wrapper for WCP

using System.Windows.Threading;
using System.Windows.Automation.Provider;
using System.Windows.Automation.Text;
using System.Windows.Automation.Peers;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Automation
{
    // see comment on InvokeProviderWrapper class for explanation of purpose and organization of these wrapper classes.
    [GeneratedComClass]
    internal partial class TextRangeProviderWrapper: MarshalByRefObject, ITextRangeProvider
    {
        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------
 
        #region Constructors

        internal TextRangeProviderWrapper( AutomationPeer peer, ITextRangeProvider iface )
        {
            _peer = peer;
            _iface = iface;
        }

        #endregion Constructors


        //------------------------------------------------------
        //
        //  Interface ITextRangeProvider
        //
        //------------------------------------------------------
 
        #region Interface ITextRangeProvider

        public ITextRangeProvider Clone()
        {
            return (ITextRangeProvider)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(CloneInternal), null);
        }

        public bool Compare(ITextRangeProvider range)
        {
            if (!(range is TextRangeProviderWrapper))
            {
                throw new ArgumentException(SR.Format(SR.TextRangeProvider_InvalidRangeProvider, "range"));
            }

            return (bool)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(CompareInternal), range);
        }

        public int CompareEndpoints(TextPatternRangeEndpoint endpoint, ITextRangeProvider targetRange, TextPatternRangeEndpoint targetEndpoint)
        {
            if (!(targetRange is TextRangeProviderWrapper))
            {
                throw new ArgumentException(SR.Format(SR.TextRangeProvider_InvalidRangeProvider, "targetRange"));
            }

            object[] args = new object[] { endpoint, targetRange, targetEndpoint };
            return (int)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(CompareEndpointsInternal), args);
        }

        public void ExpandToEnclosingUnit(TextUnit unit)
        {
            object[] args = new object[] { unit };
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(ExpandToEnclosingUnitInternal), args);
        }

        // Phase 11: [PreserveSig] with void* for VARIANT value and nint* for return (AOT-safe).
        public unsafe int FindAttribute(int attribute, void* value, int backward, nint* retVal)
        {
            object[] args = new object[] { attribute, (nint)value, backward };
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(FindAttributeInternal), args);
            return 0; // S_OK
        }

        public ITextRangeProvider FindText(string text, bool backward, bool ignoreCase)
        {
            object[] args = new object[] { text, backward, ignoreCase };
            return (ITextRangeProvider)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(FindTextInternal), args);
        }

        // Phase 11: [PreserveSig] with void* for VARIANT return (AOT-safe).
        public unsafe int GetAttributeValue(int attribute, void* retVal)
        {
            object[] args = new object[] { attribute, (nint)retVal };
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetAttributeValueInternal), args);
            return 0; // S_OK
        }

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetBoundingRectangles(nint* retVal)
        {
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetBoundingRectanglesInternal), null);
            return 0; // S_OK
        }

        public IRawElementProviderSimple GetEnclosingElement()
        {
            return (IRawElementProviderSimple)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetEnclosingElementInternal), null);
        }

        public string GetText(int maxLength)
        {
            object[] args = new object[] {maxLength};
            return (string)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetTextInternal), args);
        }

        public int Move(TextUnit unit, int count)
        {
            object[] args = new object[] { unit, count };
            return (int)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(MoveInternal), args);
        }

        public int MoveEndpointByUnit(TextPatternRangeEndpoint endpoint, TextUnit unit, int count)
        {
            object[] args = new object[] { endpoint, unit, count };
            return (int)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(MoveEndpointByUnitInternal), args);
        }

        public void MoveEndpointByRange(TextPatternRangeEndpoint endpoint, ITextRangeProvider targetRange, TextPatternRangeEndpoint targetEndpoint)
        {
            if (!(targetRange is TextRangeProviderWrapper))
            {
                throw new ArgumentException(SR.Format(SR.TextRangeProvider_InvalidRangeProvider, "targetRange"));
            }

            object[] args = new object[] { endpoint, targetRange, targetEndpoint };
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(MoveEndpointByRangeInternal), args);
        }

        public void Select()
        {
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(SelectInternal), null);
        }

        public void AddToSelection()
        {
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(AddToSelectionInternal), null);
        }

        public void RemoveFromSelection()
        {
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(RemoveFromSelectionInternal), null);
        }

        public void ScrollIntoView(bool alignToTop)
        {
            ElementUtil.Invoke(_peer, new DispatcherOperationCallback(ScrollIntoViewInternal), alignToTop);
        }

        // Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetChildren(nint* retVal)
        {
            *retVal = (nint)ElementUtil.Invoke(_peer, new DispatcherOperationCallback(GetChildrenInternal), null);
            return 0; // S_OK
        }


        #endregion Interface ITextRangeProvider


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------
 
        #region Internal Methods

        // Wrap arguments that are being returned, assuming they're not null or already wrapped.
        internal static ITextRangeProvider WrapArgument(ITextRangeProvider argument, AutomationPeer peer)
        {
            if (argument == null)
                return null;

            if (argument is TextRangeProviderWrapper)
                return argument;

            return new TextRangeProviderWrapper(peer, argument);
        }

        internal static ITextRangeProvider [] WrapArgument(ITextRangeProvider [] argument, AutomationPeer peer)
        {
            if (argument == null)
                return null;

            if (argument is TextRangeProviderWrapper [])
                return argument;

            ITextRangeProvider[] outArray = new ITextRangeProvider[argument.Length];
            for (int i = 0; i < argument.Length; i++)
            {
                outArray[i] = WrapArgument(argument[i], peer);
            }
            return outArray;
        }

        // Remove the wrapper from the argument if a wrapper exists
        internal static ITextRangeProvider UnwrapArgument(ITextRangeProvider argument)
        {
            if (argument is TextRangeProviderWrapper)
            {
                 return ((TextRangeProviderWrapper)argument)._iface;
            }

            return argument;
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------
 
        #region Private Methods

        private object CloneInternal(object unused)
        {
            return TextRangeProviderWrapper.WrapArgument( _iface.Clone(), _peer );
        }

        private object CompareInternal(object arg)
        {
            ITextRangeProvider range = (ITextRangeProvider)arg;
            return _iface.Compare( TextRangeProviderWrapper.UnwrapArgument( range ) );
        }

        private object CompareEndpointsInternal(object arg)
        {
            object[] args = (object[])arg;
            TextPatternRangeEndpoint endpoint = (TextPatternRangeEndpoint)args[0];
            ITextRangeProvider targetRange = (ITextRangeProvider)args[1];
            TextPatternRangeEndpoint targetEndpoint = (TextPatternRangeEndpoint)args[2];
            return _iface.CompareEndpoints(endpoint, TextRangeProviderWrapper.UnwrapArgument( targetRange ), targetEndpoint);
        }

        private object ExpandToEnclosingUnitInternal(object arg)
        {
            object[] args = (object[])arg;
            TextUnit unit = (TextUnit)args[0];
            _iface.ExpandToEnclosingUnit(unit);
            return null;
        }

        // Phase 11: [PreserveSig] delegation - passes VARIANT pointer through to peer.
        private unsafe object FindAttributeInternal(object arg)
        {
            object[] args = (object[])arg;
            int attribute = (int)args[0];
            nint valuePtr = (nint)args[1];
            int backward = (int)args[2];
            nint result = 0;
            _iface.FindAttribute(attribute, (void*)valuePtr, backward, &result);
            return result;
        }

        private object FindTextInternal(object arg)
        {
            object[] args = (object[])arg;
            string text = (string)args[0];
            bool backward = (bool)args[1];
            bool ignoreCase = (bool)args[2];
            return TextRangeProviderWrapper.WrapArgument( _iface.FindText(text, backward, ignoreCase), _peer );
        }

        // Phase 11: [PreserveSig] delegation - passes VARIANT pointer through to peer.
        private unsafe object GetAttributeValueInternal(object arg)
        {
            object[] args = (object[])arg;
            int attribute = (int)args[0];
            nint retValPtr = (nint)args[1];
            _iface.GetAttributeValue(attribute, (void*)retValPtr);
            return null;
            // note: if an attribute value is ever a range then we'll need to wrap/unwrap it appropriately here.
        }

        private unsafe object GetBoundingRectanglesInternal(object unused)
        {
            nint result = 0;
            _iface.GetBoundingRectangles(&result);
            return result;
        }

        private object GetEnclosingElementInternal(object unused)
        {
            return _iface.GetEnclosingElement();
        }

        private object GetTextInternal(object arg)
        {
            object[] args = (object[])arg;
            int maxLength = (int)args[0];
            return _iface.GetText(maxLength);
        }

        private object MoveInternal(object arg)
        {
            object[] args = (object[])arg;
            TextUnit unit = (TextUnit)args[0];
            int count = (int)args[1];
            return _iface.Move(unit, count);
        }

        private object MoveEndpointByUnitInternal(object arg)
        {
            object[] args = (object[])arg;
            TextPatternRangeEndpoint endpoint = (TextPatternRangeEndpoint)args[0];
            TextUnit unit = (TextUnit)args[1];
            int count = (int)args[2];
            return _iface.MoveEndpointByUnit(endpoint, unit, count);
        }

        private object MoveEndpointByRangeInternal(object arg)
        {
            object[] args = (object[])arg;
            TextPatternRangeEndpoint endpoint = (TextPatternRangeEndpoint)args[0];
            ITextRangeProvider targetRange = (ITextRangeProvider)args[1];
            TextPatternRangeEndpoint targetEndpoint = (TextPatternRangeEndpoint)args[2];
            _iface.MoveEndpointByRange(endpoint, TextRangeProviderWrapper.UnwrapArgument( targetRange ), targetEndpoint);
            return null;
        }

        private object SelectInternal(object unused)
        {
            _iface.Select();
            return null;
        }

        private object AddToSelectionInternal(object unused)
        {
            _iface.AddToSelection();
            return null;
        }

        private object RemoveFromSelectionInternal(object unused)
        {
            _iface.RemoveFromSelection();
            return null;
        }

        private object ScrollIntoViewInternal(object arg)
        {
            bool alignTop = (bool)arg;
            _iface.ScrollIntoView(alignTop);
            return null;
        }

        private unsafe object GetChildrenInternal(object unused)
        {
            nint result = 0;
            _iface.GetChildren(&result);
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
        private ITextRangeProvider _iface;

        #endregion Private Fields
    }
}
