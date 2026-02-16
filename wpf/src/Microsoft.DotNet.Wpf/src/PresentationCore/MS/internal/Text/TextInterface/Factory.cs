// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 8: Updated to use [GeneratedComInterface]/[GeneratedComClass] COM source generation.
// - Removed Phase 6 AOT guard (!RuntimeFeature.IsDynamicCodeSupported early-return).
// - Replaced Marshal.GetComInterfaceForObject with StrategyBasedComWrappers.
// - Replaced C++/CLI FontFileLoader with C# WpfFontFileLoader.
// - Replaced C++/CLI InternalFactory.CreateFontFile with C# FontFileHelper.CreateFontFile.
// - Custom font loaders now work in both AOT and non-AOT builds.

using System.Runtime.InteropServices;
using MS.Internal.Interop;
using MS.Internal.Interop.DWrite;
using MS.Internal.Text.TextInterface.Interfaces;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// The root factory interface for all DWrite objects.
    /// </summary>
    internal unsafe class Factory
    {
        private const int DWRITE_E_FILEFORMAT = unchecked((int)0x88985000L);

        // b859ee5a-d838-4b5b-a2e8-1adc7d93db48
        private static readonly Guid IID_IDWriteFactory = new Guid(0xb859ee5a, 0xd838, 0x4b5b, 0xa2, 0xe8, 0x1a, 0xdc, 0x7d, 0x93, 0xdb, 0x48);


        /// <summary>
        /// A pointer to the wrapped DWrite factory object.
        /// </summary>
        private NativeFactoryWrapper _factory;

        /// <summary>
        /// The custom loader used by WPF to load font files.
        /// </summary>
        private WpfFontFileLoader _wpfFontFileLoader;

        /// <summary>
        /// The custom loader used by WPF to load font collections.
        /// </summary>
        private FontCollectionLoader _wpfFontCollectionLoader;

        private readonly IFontSourceFactory _fontSourceFactory;

        /// <summary>
        /// Constructs a factory object.
        /// </summary>
        private Factory(FactoryType factoryType, IFontSourceCollectionFactory fontSourceCollectionFactory, IFontSourceFactory fontSourceFactory)
        {
            Initialize(factoryType);

            _fontSourceFactory = fontSourceFactory;

            // Phase 8: Removed the Phase 6 AOT guard (!RuntimeFeature.IsDynamicCodeSupported early-return).
            // Custom font loaders now use [GeneratedComInterface]/[GeneratedComClass] source-generated
            // COM wrappers, which work in both AOT and non-AOT builds.

            _wpfFontFileLoader = new WpfFontFileLoader(fontSourceFactory);
            _wpfFontCollectionLoader = new FontCollectionLoader(
                fontSourceCollectionFactory,
                _wpfFontFileLoader);

            // Register font file loader with DWrite using source-generated COM wrappers.
            IntPtr pFontFileLoader = DWriteComHelper.GetComInterfaceForObject<IDWriteFontFileLoaderMirror>(_wpfFontFileLoader);

            int hr = _factory.Value->RegisterFontFileLoader(
                (IDWriteFontFileLoader*)pFontFileLoader.ToPointer());

            Marshal.Release(pFontFileLoader);

            DWriteUtil.ConvertHresultToException(hr);

            // Register font collection loader with DWrite.
            IntPtr pCollectionLoader = DWriteComHelper.GetComInterfaceForObject<IDWriteFontCollectionLoaderMirror>(_wpfFontCollectionLoader);

            hr = _factory.Value->RegisterFontCollectionLoader(
                (IDWriteFontCollectionLoader*)pCollectionLoader.ToPointer());

            Marshal.Release(pCollectionLoader);

            DWriteUtil.ConvertHresultToException(hr);
        }

        internal IDWriteFactory* DWriteFactory
            => _factory.Value;

        /// <summary>
        /// Initializes a factory object.
        /// </summary>
        private void Initialize(FactoryType factoryType)
        {
            Guid iid = IID_IDWriteFactory;
            IDWriteFactory* factory = null;

            delegate* unmanaged<int, void*, void*, int> pfnDWriteCreateFactory = DWriteLoader.GetDWriteCreateFactoryFunctionPointer();

            int hr = pfnDWriteCreateFactory((int)DWriteTypeConverter.Convert(factoryType), &iid, &factory);

            DWriteUtil.ConvertHresultToException(hr);

            _factory = new NativeFactoryWrapper(factory, this);
        }

        /// <summary>
        /// Creates a DirectWrite factory object.
        /// </summary>
        internal static Factory Create(
            FactoryType factoryType,
            IFontSourceCollectionFactory fontSourceCollectionFactory,
            IFontSourceFactory fontSourceFactory)
        {
            return new Factory(factoryType, fontSourceCollectionFactory, fontSourceFactory);
        }

        /// <summary>
        /// Creates a font file object from a local font file.
        /// </summary>
        internal FontFile CreateFontFile(Uri filePathUri)
        {
            Native.IDWriteFontFile* dwriteFontFile = null;

            // Phase 8: Use C# FontFileHelper instead of C++/CLI InternalFactory.CreateFontFile.
            IDWriteFontFile* fontFile = null;
            int hr = FontFileHelper.CreateFontFile(_factory.Value, _wpfFontFileLoader, filePathUri, &fontFile);
            dwriteFontFile = (Native.IDWriteFontFile*)fontFile;

            if (hr != 0)
            {
                IFontSource fontSource = _fontSourceFactory.Create(filePathUri.AbsoluteUri);
                fontSource.TestFileOpenable();
            }

            GC.KeepAlive(this);

            DWriteUtil.ConvertHresultToException(hr);

            return new FontFile(dwriteFontFile);
        }

        /// <summary>
        /// Creates a font face object.
        /// </summary>
        internal FontFace CreateFontFace(Uri filePathUri, uint faceIndex)
        {
            return CreateFontFace(
                filePathUri,
                faceIndex,
                FontSimulations.None);
        }

        /// <summary>
        /// Creates a font face object.
        /// </summary>
        internal FontFace CreateFontFace(Uri filePathUri, uint faceIndex, FontSimulations fontSimulationFlags)
        {
            FontFile fontFile = CreateFontFile(filePathUri);
            Native.DWRITE_FONT_FILE_TYPE dwriteFontFileType;
            Native.DWRITE_FONT_FACE_TYPE dwriteFontFaceType;
            uint numberOfFaces = 0;

            int hr;
            if (fontFile.Analyze(
                out dwriteFontFileType,
                out dwriteFontFaceType,
                out numberOfFaces,
                &hr))
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(faceIndex, numberOfFaces);

                byte dwriteFontSimulationsFlags = DWriteTypeConverter.Convert(fontSimulationFlags);
                IDWriteFontFace* dwriteFontFace = null;
                IDWriteFontFile* dwriteFontFile = (IDWriteFontFile*)fontFile.DWriteFontFileNoAddRef;

                hr = _factory.Value->CreateFontFace(
                    (DWRITE_FONT_FACE_TYPE)dwriteFontFaceType,
                    1,
                    &dwriteFontFile,
                    faceIndex,
                    (DWRITE_FONT_SIMULATIONS)dwriteFontSimulationsFlags,
                    &dwriteFontFace);
                GC.KeepAlive(fontFile);
                GC.KeepAlive(this);

                DWriteUtil.ConvertHresultToException(hr);

                return new FontFace((Native.IDWriteFontFace*)dwriteFontFace);
            }
            else
            {
                if (hr == DWRITE_E_FILEFORMAT)
                {
                    IFontSource fontSource = _fontSourceFactory.Create(filePathUri.AbsoluteUri);
                    fontSource.TestFileOpenable();
                }
                DWriteUtil.ConvertHresultToException(hr);
            }

            return null;
        }

        /// <summary>
        /// Gets a font collection representing the set of installed fonts.
        /// </summary>
        internal FontCollection GetSystemFontCollection()
        {
            return GetSystemFontCollection(false);
        }

        /// <summary>
        /// Gets a font collection representing the set of installed fonts.
        /// </summary>
        private FontCollection GetSystemFontCollection(bool checkForUpdates)
        {
            IDWriteFontCollection* fontCollection = null;
            int checkForUpdatesInt = checkForUpdates ? 1 : 0;
            int hr = _factory.Value->GetSystemFontCollection(&fontCollection, checkForUpdatesInt);

            DWriteUtil.ConvertHresultToException(hr);

            return new FontCollection((Native.IDWriteFontCollection*)fontCollection);
        }

        /// <summary>
        /// Gets a font collection in a custom location.
        /// </summary>
        internal FontCollection GetFontCollection(Uri uri)
        {
            string uriString = uri.AbsoluteUri;
            IDWriteFontCollection* dwriteFontCollection = null;

            // Phase 8: Use source-generated COM wrappers instead of Marshal.GetComInterfaceForObject.
            IntPtr pCollectionLoader = DWriteComHelper.GetComInterfaceForObject<IDWriteFontCollectionLoaderMirror>(_wpfFontCollectionLoader);

            IDWriteFontCollectionLoader* pIDWriteFontCollectionLoader =
                (IDWriteFontCollectionLoader*)pCollectionLoader.ToPointer();

            int hr;

            fixed (char* uriStringPtr = uriString)
            {
                uint collectionKeySize = (uint)((uriString.Length + 1) * sizeof(char));
                hr = _factory.Value->CreateCustomFontCollection(pIDWriteFontCollectionLoader, uriStringPtr, collectionKeySize, &dwriteFontCollection);
            }

            Marshal.Release(pCollectionLoader);

            GC.KeepAlive(this);

            DWriteUtil.ConvertHresultToException(hr);

            return new FontCollection((Native.IDWriteFontCollection*)dwriteFontCollection);
        }

        internal TextAnalyzer CreateTextAnalyzer()
        {
            IDWriteTextAnalyzer* textAnalyzer = null;

            _factory.Value->CreateTextAnalyzer(&textAnalyzer);

            return new TextAnalyzer((Native.IDWriteTextAnalyzer*)textAnalyzer);
        }

        internal static bool IsLocalUri(Uri uri)
        {
            return uri.IsFile && uri.IsLoopback && !uri.IsUnc;
        }

        private sealed unsafe class NativeFactoryWrapper : NativeIUnknownWrapper<IDWriteFactory>
        {
            private readonly Factory _managedFactory;

            public NativeFactoryWrapper(void* nativePointer, Factory managedFactory)
                : base(nativePointer)
            {
                _managedFactory = managedFactory;
            }

            protected override bool ReleaseHandle()
            {
                // Unregister font collection loader.
                FontCollectionLoader wpfFontCollectionLoader = _managedFactory._wpfFontCollectionLoader;
                if (wpfFontCollectionLoader != null)
                {
                    IntPtr pCollectionLoader = DWriteComHelper.GetComInterfaceForObject<IDWriteFontCollectionLoaderMirror>(wpfFontCollectionLoader);

                    Value->UnregisterFontCollectionLoader((IDWriteFontCollectionLoader*)pCollectionLoader.ToPointer());
                    Marshal.Release(pCollectionLoader);
                    _managedFactory._wpfFontCollectionLoader = null;
                }

                // Unregister font file loader.
                WpfFontFileLoader wpfFontFileLoader = _managedFactory._wpfFontFileLoader;
                if (wpfFontFileLoader != null)
                {
                    IntPtr pFileLoader = DWriteComHelper.GetComInterfaceForObject<IDWriteFontFileLoaderMirror>(wpfFontFileLoader);

                    Value->UnregisterFontFileLoader((IDWriteFontFileLoader*)pFileLoader.ToPointer());
                    Marshal.Release(pFileLoader);
                    _managedFactory._wpfFontFileLoader = null;
                }

                return base.ReleaseHandle();
            }
        }
    }
}
