// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: COM source-generated DirectWrite mirror interfaces.
// These interfaces mirror native DWrite COM interfaces and are used by WPF's custom font
// loader infrastructure. [GeneratedComInterface] enables AOT-compatible COM interop
// (replacing the previous [ComImport] definitions that required runtime COM support).
//
// Vtable method order must exactly match the native DWrite interface definitions.

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// Mirror of IDWriteFontCollectionLoader. The font collection loader interface is used to
    /// construct a collection of fonts given a particular type of key.
    /// </summary>
    [GeneratedComInterface]
    [Guid("cca920e4-52f0-492b-bfa8-29c72ee0a468")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal unsafe partial interface IDWriteFontCollectionLoaderMirror
    {
        /// <summary>
        /// Creates a font file enumerator object that encapsulates a collection of font files.
        /// The font system calls back to this interface to create a font collection.
        /// </summary>
        [PreserveSig]
        int CreateEnumeratorFromKey(
            IntPtr factory,
            void* collectionKey,
            uint collectionKeySize,
            IntPtr* fontFileEnumerator
            );
    }

    /// <summary>
    /// Mirror of IDWriteFontFileLoader. Font file loader interface handles loading font file
    /// resources of a particular type from a key.
    /// </summary>
    [GeneratedComInterface]
    [Guid("727cad4e-d6af-4c9e-8a08-d695b11caa49")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal unsafe partial interface IDWriteFontFileLoaderMirror
    {
        /// <summary>
        /// Creates a font file stream object that encapsulates an open file resource.
        /// The resource is closed when the last reference to fontFileStream is released.
        /// </summary>
        [PreserveSig]
        int CreateStreamFromKey(
            void* fontFileReferenceKey,
            uint fontFileReferenceKeySize,
            IntPtr* fontFileStream
            );
    }

    /// <summary>
    /// Mirror of IDWriteFontFileEnumerator. The font file enumerator interface encapsulates
    /// a collection of font files. The font system uses this interface to enumerate font files
    /// when building a font collection.
    /// </summary>
    [GeneratedComInterface]
    [Guid("72755049-5ff7-435d-8348-4be97cfa6c7c")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal unsafe partial interface IDWriteFontFileEnumeratorMirror
    {
        /// <summary>
        /// Advances to the next font file in the collection.
        /// </summary>
        /// <param name="hasCurrentFile">Receives nonzero if the enumerator advances to a file,
        /// or zero if the enumerator advanced past the last file in the collection.</param>
        [PreserveSig]
        int MoveNext(
            int* hasCurrentFile
            );

        /// <summary>
        /// Gets a reference to the current font file.
        /// </summary>
        /// <param name="fontFile">Pointer to the newly created IDWriteFontFile.</param>
        [PreserveSig]
        int GetCurrentFontFile(
            void** fontFile
            );
    }

    /// <summary>
    /// Mirror of IDWriteFontFileStream. The interface for loading font file data.
    /// </summary>
    [GeneratedComInterface]
    [Guid("6d4865fe-0ab8-4d91-8f62-5dd6be34a3e0")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal unsafe partial interface IDWriteFontFileStreamMirror
    {
        /// <summary>
        /// Reads a fragment from a file.
        /// </summary>
        [PreserveSig]
        int ReadFileFragment(
            void** fragmentStart,
            ulong fileOffset,
            ulong fragmentSize,
            void** fragmentContext
            );

        /// <summary>
        /// Releases a fragment from a file.
        /// </summary>
        [PreserveSig]
        void ReleaseFileFragment(
            void* fragmentContext
            );

        /// <summary>
        /// Obtains the total size of a file.
        /// </summary>
        [PreserveSig]
        int GetFileSize(
            ulong* fileSize
            );

        /// <summary>
        /// Obtains the last modified time of the file.
        /// </summary>
        [PreserveSig]
        int GetLastWriteTime(
            ulong* lastWriteTime
            );
    }
}
