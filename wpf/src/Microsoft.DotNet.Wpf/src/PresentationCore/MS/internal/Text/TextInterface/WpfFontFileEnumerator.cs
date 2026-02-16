// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: C# port of DirectWriteForwarder's C++/CLI FontFileEnumerator class.
// Implements IDWriteFontFileEnumeratorMirror with [GeneratedComClass] for AOT-compatible COM interop.
//
// DWrite calls MoveNext/GetCurrentFontFile to iterate over font files in a collection.
// This implementation wraps an IEnumerator<IFontSource> and creates IDWriteFontFile objects
// for each font source via the DWrite factory.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using MS.Internal.Interop.DWrite;

namespace MS.Internal.Text.TextInterface
{
    [GeneratedComClass]
    internal sealed unsafe partial class WpfFontFileEnumerator : IDWriteFontFileEnumeratorMirror
    {
        private const int S_OK = 0;
        private const int E_INVALIDARG = unchecked((int)0x80070057);
        private const int E_FAIL = unchecked((int)0x80004005);

        private readonly IEnumerator<IFontSource> _fontSourceCollectionEnumerator;
        private readonly WpfFontFileLoader _fontFileLoader;
        private readonly IDWriteFactory* _factory;

        internal WpfFontFileEnumerator(
            IEnumerable<IFontSource> fontSourceCollection,
            WpfFontFileLoader fontFileLoader,
            IDWriteFactory* factory)
        {
            _fontSourceCollectionEnumerator = fontSourceCollection.GetEnumerator();
            _fontFileLoader = fontFileLoader;
            // AddRef the factory to prevent it from being released while we hold a reference.
            factory->AddRef();
            _factory = factory;
        }

        /// <summary>
        /// Advances to the next font file in the collection.
        /// </summary>
        public int MoveNext(int* hasCurrentFile)
        {
            int hr = S_OK;
            try
            {
                bool advanced = _fontSourceCollectionEnumerator.MoveNext();
                *hasCurrentFile = advanced ? 1 : 0;
            }
            catch (Exception exception)
            {
                hr = Marshal.GetHRForException(exception);
            }
            return hr;
        }

        /// <summary>
        /// Gets a reference to the current font file by creating an IDWriteFontFile via the factory.
        /// </summary>
        public int GetCurrentFontFile(void** fontFile)
        {
            if (fontFile == null)
            {
                return E_INVALIDARG;
            }

            // Create a font file for the current font source using our C# CreateFontFile helper.
            // This replaces the C++/CLI InternalFactory::CreateFontFile call.
            IDWriteFontFile* dwriteFontFile = null;
            int hr = FontFileHelper.CreateFontFile(_factory, _fontFileLoader, _fontSourceCollectionEnumerator.Current.Uri, &dwriteFontFile);
            *fontFile = dwriteFontFile;
            return hr;
        }
    }
}
