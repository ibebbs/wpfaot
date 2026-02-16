// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: C# replacement for DirectWriteForwarder's C++/CLI InternalFactory::CreateFontFile.
// Creates IDWriteFontFile objects via the DWrite factory, handling both local and non-local URIs.
//
// For local files: uses IDWriteFactory::CreateFontFileReference (DWrite's built-in local loader).
// For non-local files (embedded/URI): uses IDWriteFactory::CreateCustomFontFileReference with
// our WpfFontFileLoader registered as the custom font file loader.

using System;
using System.Runtime.InteropServices;
using MS.Internal.Interop.DWrite;

namespace MS.Internal.Text.TextInterface
{
    internal static unsafe class FontFileHelper
    {

        /// <summary>
        /// Creates an IDWriteFontFile* from a URI, using either the DWrite built-in local font
        /// file loader or our custom font file loader implementation.
        /// </summary>
        internal static int CreateFontFile(
            IDWriteFactory* factory,
            WpfFontFileLoader fontFileLoader,
            Uri filePathUri,
            IDWriteFontFile** dwriteFontFile)
        {
            bool isLocal = filePathUri.IsFile && filePathUri.IsLoopback && !filePathUri.IsUnc;
            int hr;

            if (isLocal)
            {
                // For local files, use DWrite's built-in font file reference.
                // Pass null for lastWriteTime to let DWrite determine it.
                fixed (char* pathPtr = filePathUri.LocalPath)
                {
                    hr = factory->CreateFontFileReference(pathPtr, null, dwriteFontFile);
                }
            }
            else
            {
                // For non-local files (embedded resources, URIs), use our custom font file loader.
                string filePath = filePathUri.AbsoluteUri;

                // Get the COM interface pointer for our font file loader.
                // Must QI for the specific interface so DWrite gets the correct vtable.
                IntPtr pLoader = DWriteComHelper.GetComInterfaceForObject<IDWriteFontFileLoaderMirror>(fontFileLoader);

                try
                {
                    fixed (char* pathPtr = filePath)
                    {
                        uint keySize = (uint)((filePath.Length + 1) * sizeof(char));
                        hr = factory->CreateCustomFontFileReference(
                            pathPtr,
                            keySize,
                            (IDWriteFontFileLoader*)pLoader.ToPointer(),
                            dwriteFontFile);
                    }
                }
                finally
                {
                    Marshal.Release(pLoader);
                }
            }

            return hr;
        }
    }
}
