using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Transpro
{
    public static class Debug
    {
#if DEBUG
        public readonly static bool EnableDebugInfo = true;
#else
        public readonly static bool EnableDebugInfo = false;
#endif
        private static int _index = -1;
        public static void SaveProjection(int[] Histogram, string FileName = "projection")
        {
            if (!EnableDebugInfo) return;
            int width = Histogram.Length;
            int height = Histogram.Max();
            var img = new Image<Gray, byte>(width, height, new Gray(255));
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < Histogram[x]; y++)
                {
                    img.Data[y, x, 0] = 0;
                }
            }
            int currentIndex = Interlocked.Increment(ref _index);
            img.Save($"{FileName}_{currentIndex}.png");
        }

        public static void SaveImage<T>(ref Image<T, byte> Img, string FileName = "image") where T : struct, IColor
        {
            if (!EnableDebugInfo) return;
            int currentIndex = Interlocked.Increment(ref _index);
            Img.Save($"{FileName}_{currentIndex}.png");
        }
    }
}
