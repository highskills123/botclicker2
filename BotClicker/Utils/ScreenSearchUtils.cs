using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Serilog;

namespace BotClicker.Utils
{
    /// <summary>
    /// Provides screen-capture and template-matching utilities used by the
    /// AutoDetect click-location mode.  The algorithm captures the full
    /// virtual desktop (all monitors) as a bitmap, then slides the template
    /// image across it and returns the screen position with the lowest
    /// normalised pixel difference (Sum of Absolute Differences, SAD).
    /// A match is accepted only when its confidence exceeds
    /// <see cref="MATCH_THRESHOLD"/> (0 = perfect match, 1 = worst possible).
    /// </summary>
    public static class ScreenSearchUtils
    {
        /// <summary>
        /// Maximum acceptable normalised SAD score (0–1).
        /// Lower values require a more exact match.
        /// </summary>
        public const double MATCH_THRESHOLD = 0.08;

        /// <summary>
        /// Searches the full virtual desktop for <paramref name="templatePath"/>
        /// and returns the centre of the best matching region, or <c>null</c>
        /// when no sufficiently good match is found.
        /// </summary>
        /// <param name="templatePath">Absolute path to the reference image (PNG, BMP, JPG, …).</param>
        /// <returns>Screen coordinates of the template centre, or <c>null</c>.</returns>
        public static Point? FindOnScreen(string templatePath)
        {
            if (string.IsNullOrEmpty(templatePath))
            {
                Log.Warning("ScreenSearchUtils.FindOnScreen: templatePath is empty");
                return null;
            }

            Bitmap screen = null;
            Bitmap template = null;

            try
            {
                template = new Bitmap(templatePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ScreenSearchUtils: failed to load template image from {Path}", templatePath);
                return null;
            }

            try
            {
                // Capture the entire virtual desktop (spans all monitors).
                Rectangle virtualBounds = SystemInformation.VirtualScreen;
                screen = new Bitmap(virtualBounds.Width, virtualBounds.Height, PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(screen))
                {
                    g.CopyFromScreen(virtualBounds.Location, Point.Empty, virtualBounds.Size);
                }

                Log.Debug("ScreenSearchUtils: screen={W}x{H}, template={TW}x{TH}",
                    screen.Width, screen.Height, template.Width, template.Height);

                if (template.Width > screen.Width || template.Height > screen.Height)
                {
                    Log.Warning("ScreenSearchUtils: template is larger than the screen; no match possible");
                    return null;
                }

                Point? bestMatch = FindBestMatch(screen, template, out double bestScore);

                Log.Information("ScreenSearchUtils: best score={Score:F4}, threshold={Threshold:F4}, match={Match}",
                    bestScore, MATCH_THRESHOLD, bestMatch.HasValue ? $"({bestMatch.Value.X},{bestMatch.Value.Y})" : "none");

                if (bestMatch.HasValue)
                {
                    // Translate from virtual-screen coordinates back to absolute screen coordinates.
                    return new Point(
                        bestMatch.Value.X + virtualBounds.Left,
                        bestMatch.Value.Y + virtualBounds.Top);
                }

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ScreenSearchUtils: unexpected error during screen search");
                return null;
            }
            finally
            {
                screen?.Dispose();
                template?.Dispose();
            }
        }

        /// <summary>
        /// Slides <paramref name="template"/> over <paramref name="screen"/> and returns
        /// the position with the lowest normalised SAD score together with that score.
        /// Returns <c>null</c> when the score exceeds <see cref="MATCH_THRESHOLD"/>.
        /// </summary>
        private static Point? FindBestMatch(Bitmap screen, Bitmap template, out double bestScore)
        {
            int sw = screen.Width, sh = screen.Height;
            int tw = template.Width, th = template.Height;

            BitmapData screenData = screen.LockBits(
                new Rectangle(0, 0, sw, sh), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData templateData = template.LockBits(
                new Rectangle(0, 0, tw, th), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            bestScore = double.MaxValue;
            int bestX = -1, bestY = -1;

            try
            {
                unsafe
                {
                    byte* screenPtr = (byte*)screenData.Scan0;
                    byte* templatePtr = (byte*)templateData.Scan0;
                    int screenStride = screenData.Stride;
                    int templateStride = templateData.Stride;

                    long maxSad = (long)tw * th * 3 * 255; // max possible SAD (3 channels)
                    bool earlyExit = false;

                    for (int y = 0; y <= sh - th && !earlyExit; y++)
                    {
                        for (int x = 0; x <= sw - tw && !earlyExit; x++)
                        {
                            long sad = 0;

                            for (int ty = 0; ty < th; ty++)
                            {
                                byte* sRow = screenPtr + (y + ty) * screenStride + x * 4;
                                byte* tRow = templatePtr + ty * templateStride;

                                for (int tx = 0; tx < tw; tx++)
                                {
                                    // BGRA layout — compare B, G, R channels only
                                    sad += Math.Abs(sRow[0] - tRow[0]); // B
                                    sad += Math.Abs(sRow[1] - tRow[1]); // G
                                    sad += Math.Abs(sRow[2] - tRow[2]); // R
                                    sRow += 4;
                                    tRow += 4;
                                }
                            }

                            double score = (double)sad / maxSad;
                            if (score < bestScore)
                            {
                                bestScore = score;
                                bestX = x;
                                bestY = y;
                            }

                            // Early exit: perfect or near-perfect match found.
                            if (bestScore < 0.001)
                                earlyExit = true;
                        }
                    }
                }
            }
            finally
            {
                screen.UnlockBits(screenData);
                template.UnlockBits(templateData);
            }

            if (bestScore <= MATCH_THRESHOLD && bestX >= 0)
            {
                // Return centre of the matched region.
                return new Point(bestX + tw / 2, bestY + th / 2);
            }

            return null;
        }
    }
}
