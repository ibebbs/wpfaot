// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: C# port of DirectWriteForwarder's C++/CLI FontFileLoader class.
// Implements IDWriteFontFileLoaderMirror with [GeneratedComClass] for AOT-compatible COM interop.
//
// DWrite calls CreateStreamFromKey when it needs to read font file data for a non-local font
// (embedded resource, URI, etc.). This implementation creates a WpfFontFileStream that provides
// the font data via the IFontSource abstraction.

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Text.TextInterface
{
    [GeneratedComClass]
    internal sealed unsafe partial class WpfFontFileLoader : IDWriteFontFileLoaderMirror
    {
        private const int S_OK = 0;
        private const int E_INVALIDARG = unchecked((int)0x80070057);

        private readonly IFontSourceFactory _fontSourceFactory;

        internal WpfFontFileLoader(IFontSourceFactory fontSourceFactory)
        {
            _fontSourceFactory = fontSourceFactory;
        }

        /// <summary>
        /// Creates a font file stream object that encapsulates an open file resource.
        /// The resource is closed when the last reference to fontFileStream is released.
        /// </summary>
        /// <param name="fontFileReferenceKey">Null-terminated URI string identifying the font file.</param>
        /// <param name="fontFileReferenceKeySize">Size of the key in bytes.</param>
        /// <param name="fontFileStream">Receives a COM interface pointer to the new IDWriteFontFileStream.</param>
        public int CreateStreamFromKey(void* fontFileReferenceKey, uint fontFileReferenceKeySize, IntPtr* fontFileStream)
        {
            uint numberOfCharacters = fontFileReferenceKeySize / sizeof(char);
            if (fontFileStream == null
                || (fontFileReferenceKeySize % sizeof(char) != 0)
                || (numberOfCharacters <= 1)
                || (((char*)fontFileReferenceKey)[numberOfCharacters - 1] != '\0'))
            {
                return E_INVALIDARG;
            }

            *fontFileStream = IntPtr.Zero;

            string uriString = new string((char*)fontFileReferenceKey);
            int hr = S_OK;

            try
            {
                IFontSource fontSource = _fontSourceFactory.Create(uriString);
                WpfFontFileStream stream = new WpfFontFileStream(fontSource);

                // Get a COM interface pointer for the stream using source-generated COM wrappers.
                // Must QI for the specific interface so DWrite gets the correct vtable.
                IntPtr pStream = DWriteComHelper.GetComInterfaceForObject<IDWriteFontFileStreamMirror>(stream);
                *fontFileStream = pStream;
            }
            catch (Exception exception)
            {
                hr = Marshal.GetHRForException(exception);
            }

            return hr;
        }
    }
}
