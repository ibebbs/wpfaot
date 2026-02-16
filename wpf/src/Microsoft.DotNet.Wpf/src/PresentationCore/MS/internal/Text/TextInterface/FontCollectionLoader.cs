// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: Updated to use [GeneratedComClass] and StrategyBasedComWrappers for AOT compatibility.
// Replaced FontFileLoader (C++/CLI) with WpfFontFileLoader (C#).
// Replaced FontFileEnumerator (C++/CLI) with WpfFontFileEnumerator (C#).
// Replaced Marshal.GetComInterfaceForObject with StrategyBasedComWrappers.

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using MS.Internal.Interop.DWrite;

namespace MS.Internal.Text.TextInterface
{
    [GeneratedComClass]
    internal sealed unsafe partial class FontCollectionLoader : IDWriteFontCollectionLoaderMirror
    {
        private const int S_OK = unchecked((int)0L);
        private const int E_INVALIDARG = unchecked((int)0x80070057L);

        private readonly IFontSourceCollectionFactory _fontSourceCollectionFactory;
        private readonly WpfFontFileLoader _fontFileLoader;

        internal FontCollectionLoader(IFontSourceCollectionFactory fontSourceCollectionFactory, WpfFontFileLoader fontFileLoader)
        {
            _fontSourceCollectionFactory = fontSourceCollectionFactory;
            _fontFileLoader = fontFileLoader;
        }

        /// <summary>
        /// Creates a font file enumerator object that encapsulates a collection of font files.
        /// The font system calls back to this interface to create a font collection.
        /// </summary>
        public int CreateEnumeratorFromKey(IntPtr factory, void* collectionKey, uint collectionKeySize, IntPtr* fontFileEnumerator)
        {
            uint numberOfCharacters = collectionKeySize / sizeof(char);
            if ((fontFileEnumerator == null)
                || (collectionKeySize % sizeof(char) != 0)
                || (numberOfCharacters <= 1)
                || (((char*)collectionKey)[numberOfCharacters - 1] != '\0'))
            {
                return E_INVALIDARG;
            }

            *fontFileEnumerator = IntPtr.Zero;

            string uriString = new string((char*)collectionKey);
            int hr = S_OK;

            try
            {
                IFontSourceCollection fontSourceCollection = _fontSourceCollectionFactory.Create(uriString);
                WpfFontFileEnumerator fontFileEnum = new WpfFontFileEnumerator(
                    fontSourceCollection,
                    _fontFileLoader,
                    (IDWriteFactory*)factory.ToPointer());

                // Get COM interface pointer using source-generated COM wrappers (AOT-compatible).
                IntPtr pEnumerator = DWriteComHelper.GetComInterfaceForObject<IDWriteFontFileEnumeratorMirror>(fontFileEnum);
                *fontFileEnumerator = pEnumerator;
            }
            catch (Exception exception)
            {
                hr = Marshal.GetHRForException(exception);
            }

            return hr;
        }
    }
}
