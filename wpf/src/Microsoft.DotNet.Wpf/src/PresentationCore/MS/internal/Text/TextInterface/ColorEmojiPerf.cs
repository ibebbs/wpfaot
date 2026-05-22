// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Diagnostics;
using System.Threading;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// Process-wide perf counters for the COLRv1 paint-tree walker. All increments are
    /// Interlocked.Increment / Interlocked.Add — sub-nanosecond on the hot path. There is
    /// no allocation, no formatting, and no environment-variable check; calls compile down
    /// to ~3 instructions each, so we can leave them on by default.
    ///
    /// Use <see cref="Snapshot"/> to read a formatted string of the current totals (for
    /// surfacing in diagnostic UIs / logs) and <see cref="Reset"/> to clear the totals
    /// (useful when measuring a single render pass in isolation).
    /// </summary>
    internal static class ColorEmojiPerf
    {
        // Glyphs entering BuildGlyphDrawing (one per glyph that has a non-NONE root paint type).
        internal static long GlyphsBuilt;
        // Per-typeface Drawing cache.
        internal static long DrawingCacheHits;
        internal static long DrawingCacheMisses;
        // Walker-internal ComputeGlyphOutline cache.
        internal static long OutlineCacheHits;
        internal static long OutlineCacheMisses;
        // Cumulative Stopwatch ticks (use Stopwatch.Frequency to convert to seconds).
        internal static long BuildGlyphDrawingTicks;
        internal static long ComputeGlyphOutlineTicks;
        // Element / brush counts across all walks.
        internal static long PaintElementsVisited;
        internal static long BrushesBuilt;

        internal static void IncBuildGlyph() => Interlocked.Increment(ref GlyphsBuilt);
        internal static void IncDrawingCacheHit() => Interlocked.Increment(ref DrawingCacheHits);
        internal static void IncDrawingCacheMiss() => Interlocked.Increment(ref DrawingCacheMisses);
        internal static void IncOutlineCacheHit() => Interlocked.Increment(ref OutlineCacheHits);
        internal static void IncOutlineCacheMiss() => Interlocked.Increment(ref OutlineCacheMisses);
        internal static void IncPaintElement() => Interlocked.Increment(ref PaintElementsVisited);
        internal static void IncBrushBuilt() => Interlocked.Increment(ref BrushesBuilt);

        internal static void AddBuildTicks(long ticks) => Interlocked.Add(ref BuildGlyphDrawingTicks, ticks);
        internal static void AddOutlineTicks(long ticks) => Interlocked.Add(ref ComputeGlyphOutlineTicks, ticks);

        internal static void Reset()
        {
            Interlocked.Exchange(ref GlyphsBuilt, 0);
            Interlocked.Exchange(ref DrawingCacheHits, 0);
            Interlocked.Exchange(ref DrawingCacheMisses, 0);
            Interlocked.Exchange(ref OutlineCacheHits, 0);
            Interlocked.Exchange(ref OutlineCacheMisses, 0);
            Interlocked.Exchange(ref BuildGlyphDrawingTicks, 0);
            Interlocked.Exchange(ref ComputeGlyphOutlineTicks, 0);
            Interlocked.Exchange(ref PaintElementsVisited, 0);
            Interlocked.Exchange(ref BrushesBuilt, 0);
        }

        internal static string Snapshot()
        {
            double freq = Stopwatch.Frequency;
            double buildMs = BuildGlyphDrawingTicks * 1000.0 / freq;
            double outlineMs = ComputeGlyphOutlineTicks * 1000.0 / freq;
            long drawingLookups = DrawingCacheHits + DrawingCacheMisses;
            long outlineLookups = OutlineCacheHits + OutlineCacheMisses;
            double drawingHitRate = drawingLookups == 0 ? 0 : 100.0 * DrawingCacheHits / drawingLookups;
            double outlineHitRate = outlineLookups == 0 ? 0 : 100.0 * OutlineCacheHits / outlineLookups;

            return
                $"glyphs built: {GlyphsBuilt}  "
                + $"drawing-cache: {DrawingCacheHits}/{drawingLookups} ({drawingHitRate:F1}% hit)  "
                + $"outline-cache: {OutlineCacheHits}/{outlineLookups} ({outlineHitRate:F1}% hit)  "
                + $"paint-elems: {PaintElementsVisited}  brushes: {BrushesBuilt}  "
                + $"build={buildMs:F2}ms  computeOutline={outlineMs:F2}ms";
        }
    }
}
