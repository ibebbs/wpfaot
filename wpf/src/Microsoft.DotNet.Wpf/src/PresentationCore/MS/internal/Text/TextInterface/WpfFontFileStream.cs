// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: C# port of DirectWriteForwarder's C++/CLI FontFileStream class.
// Implements IDWriteFontFileStreamMirror with [GeneratedComClass] for AOT-compatible COM interop.

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Text.TextInterface
{
    [GeneratedComClass]
    internal sealed unsafe partial class WpfFontFileStream : IDWriteFontFileStreamMirror, IDisposable
    {
        private const int S_OK = 0;
        private const int E_INVALIDARG = unchecked((int)0x80070057);
        private const int E_FAIL = unchecked((int)0x80004005);

        private UnmanagedMemoryStream _fontSourceStream;
        private byte* _fontSourcePointer;
        private long _lastWriteTime;
        private bool _disposed;

        /// <summary>
        /// Creates a new font file stream for the specified font source.
        /// </summary>
        internal WpfFontFileStream(IFontSource fontSource)
        {
            // Use GetUnmanagedStream() which returns a copy of the stream content.
            // Previously GetStream() was used, but it caused crashes in XPS scenarios
            // where the stream could be disposed by the document viewer.
            _fontSourceStream = fontSource.GetUnmanagedStream();
            _fontSourcePointer = _fontSourceStream.PositionPointer - _fontSourceStream.Position;
            try
            {
                _lastWriteTime = fontSource.GetLastWriteTimeUtc().ToFileTimeUtc();
            }
            catch (ArgumentOutOfRangeException)
            {
                // The resulting file time would represent a date before 1601-01-01 UTC.
                _lastWriteTime = -1;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _fontSourceStream?.Close();
                _disposed = true;
            }
        }

        /// <summary>
        /// Reads a fragment from a file. Returns a pointer into the memory-mapped font data.
        /// </summary>
        public int ReadFileFragment(void** fragmentStart, ulong fileOffset, ulong fragmentSize, void** fragmentContext)
        {
            try
            {
                if (fragmentContext == null || fragmentStart == null
                    || fileOffset > (ulong)long.MaxValue
                    || fragmentSize > (ulong)int.MaxValue
                    || fileOffset > ulong.MaxValue - fragmentSize
                    || fileOffset + fragmentSize > (ulong)_fontSourceStream.Length)
                {
                    return E_INVALIDARG;
                }

                // Return a pointer to the font data already loaded in memory
                // (the font source resource is mmapped into the process' address space).
                *fragmentStart = _fontSourcePointer + fileOffset;
                *fragmentContext = null;
            }
            catch (Exception exception)
            {
                return Marshal.GetHRForException(exception);
            }

            return S_OK;
        }

        /// <summary>
        /// Releases a fragment from a file. No-op because we use memory-mapped data.
        /// </summary>
        public void ReleaseFileFragment(void* fragmentContext)
        {
            // No-op: fragments point directly into memory-mapped data.
        }

        /// <summary>
        /// Obtains the total size of a file.
        /// </summary>
        public int GetFileSize(ulong* fileSize)
        {
            if (fileSize == null)
            {
                return E_INVALIDARG;
            }

            try
            {
                *fileSize = (ulong)_fontSourceStream.Length;
            }
            catch (Exception exception)
            {
                return Marshal.GetHRForException(exception);
            }

            return S_OK;
        }

        /// <summary>
        /// Obtains the last modified time of the file.
        /// </summary>
        public int GetLastWriteTime(ulong* lastWriteTime)
        {
            if (_lastWriteTime < 0)
            {
                return E_FAIL;
            }

            if (lastWriteTime == null)
            {
                return E_INVALIDARG;
            }

            *lastWriteTime = (ulong)_lastWriteTime;
            return S_OK;
        }
    }
}
