
using Skovokh_Translator.SelfContained;
using System;
using System.Collections.Generic;
using System.IO;

namespace Skovokh_Translator.Self_Contained
{
    public sealed class GeneratedImage
    {
        public int Width { get; }
        public int Height { get; }
        public int[] Pixels { get; }

        public GeneratedImage(int width, int height, int[] pixels)
        {
            Width = width;
            Height = height;
            Pixels = pixels;
        }

        public int GetPixel(int x, int y) => Pixels[y * Width + x];

        /// <summary>
        /// Saves the 0/1 pixel buffer as an uncompressed 24-bit BMP without System.Drawing.
        /// </summary>
        public void SaveAsBmp(string filePath)
        {
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            int rowStride = (Width * 3 + 3) & ~3;
            int pixelDataSize = rowStride * Height;
            int fileSize = 54 + pixelDataSize;

            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs);

            // BITMAPFILEHEADER (14 bytes).
            bw.Write((byte)'B');
            bw.Write((byte)'M');
            bw.Write(fileSize);
            bw.Write((ushort)0);
            bw.Write((ushort)0);
            bw.Write(54);

            // BITMAPINFOHEADER (40 bytes).
            bw.Write(40);
            bw.Write(Width);
            bw.Write(Height);
            bw.Write((ushort)1);
            bw.Write((ushort)24);
            bw.Write(0);
            bw.Write(pixelDataSize);
            bw.Write(0);
            bw.Write(0);
            bw.Write(0);
            bw.Write(0);

            byte[] rowBuffer = new byte[rowStride];

            for (int y = Height - 1; y >= 0; y--)
            {
                Array.Clear(rowBuffer, 0, rowStride);
                int rowOffset = y * Width;
                for (int x = 0; x < Width; x++)
                {
                    byte v = Pixels[rowOffset + x] != 0 ? (byte)255 : (byte)0;
                    int idx = x * 3;
                    rowBuffer[idx] = v;
                    rowBuffer[idx + 1] = v;
                    rowBuffer[idx + 2] = v;
                }
                bw.Write(rowBuffer);
            }
        }
    }

    public static class ImageGeneration
    {
        private static int GetMinWidthFromLayerMode(LayerMode mode) =>
            mode switch
            {
                LayerMode.TenlettersALayer => 200,
                LayerMode.TwentyLettersALayer => 400,
                LayerMode.ThirtyLettersALayer => 650,
                _ => throw new NotImplementedException()
            };

        private static int GetCharCountFromLayerMode(LayerMode mode) =>
            mode switch
            {
                LayerMode.TenlettersALayer => 10,
                LayerMode.TwentyLettersALayer => 20,
                LayerMode.ThirtyLettersALayer => 30,
                _ => throw new NotImplementedException()
            };

        public static GeneratedImage CombineImages(string[] imageKeys, LayerMode mode)
        {
            if (imageKeys == null || imageKeys.Length == 0)
                throw new ArgumentException("At least one glyph image key is required.", nameof(imageKeys));

            int charCount = GetCharCountFromLayerMode(mode);
            var lines = new List<List<(int Width, int Height, int[] Pixels)>> { new() };

            int i = 0;
            foreach (var key in imageKeys)
            {
                if (!BakedImages.Images.TryGetValue(key, out var glyph))
                    throw new KeyNotFoundException($"Baked image '{key}' was not found in BakedImages.Images.");

                lines[^1].Add(glyph);
                i++;

                if (i == charCount)
                {
                    if (BakedImages.Images.TryGetValue("arrow", out var arrowGlyph))
                        lines[^1].Add(arrowGlyph);

                    lines.Add(new List<(int, int, int[])>());
                    i = 0;
                }
            }

            if (lines.Count > 1 && lines[^1].Count == 0)
                lines.RemoveAt(lines.Count - 1);

            const int horizontalPadding = 5;
            const int glyphSpacing = 5;
            const int verticalPadding = 5;

            int finalWidth = GetMinWidthFromLayerMode(mode);
            var lineHeights = new int[lines.Count];

            for (int l = 0; l < lines.Count; l++)
            {
                int lineW = horizontalPadding;
                int maxH = 0;

                for (int g = 0; g < lines[l].Count; g++)
                {
                    var glyph = lines[l][g];
                    lineW += glyph.Width + glyphSpacing;
                    if (glyph.Height > maxH)
                        maxH = glyph.Height;
                }

                lineW += horizontalPadding;
                if (lineW > finalWidth)
                    finalWidth = lineW;

                lineHeights[l] = Math.Max(35, maxH + verticalPadding * 2);
            }

            int finalHeight = verticalPadding;
            for (int l = 0; l < lineHeights.Length; l++)
                finalHeight += lineHeights[l] + (l == 0 ? verticalPadding : 0);

            int[] canvas = new int[finalWidth * finalHeight];

            int currentY = 0;
            for (int l = 0; l < lines.Count; l++)
            {
                int currentX = horizontalPadding;
                int drawY = currentY + verticalPadding;

                foreach (var glyph in lines[l])
                {
                    BlitGlyph(canvas, finalWidth, finalHeight, glyph, currentX, drawY);
                    currentX += glyph.Width + glyphSpacing;
                }

                currentY += lineHeights[l] + (l == 0 ? verticalPadding : 0);
            }

            return new GeneratedImage(finalWidth, finalHeight, canvas);
        }

        private static void BlitGlyph(
            int[] canvas,
            int canvasWidth,
            int canvasHeight,
            (int Width, int Height, int[] Pixels) glyph,
            int destX,
            int destY)
        {
            for (int y = 0; y < glyph.Height; y++)
            {
                int cy = destY + y;
                if (cy < 0 || cy >= canvasHeight)
                    continue;

                int srcRow = y * glyph.Width;
                int dstRow = cy * canvasWidth;

                for (int x = 0; x < glyph.Width; x++)
                {
                    int cx = destX + x;
                    if (cx < 0 || cx >= canvasWidth)
                        continue;

                    if (glyph.Pixels[srcRow + x] != 0)
                        canvas[dstRow + cx] = 1;
                }
            }
        }
    }
}