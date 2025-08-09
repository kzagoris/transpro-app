using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Features2D;
using Emgu.Util;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Emgu.CV.Util;

namespace Transpro.Segmentation
{
    public class MorphologyBased
    {
        public IEnumerable<Rectangle> GetSegments(Image<Gray, byte> grayBin, int Interations = 1, int KernelSizeX = 5, int KernelSizeY = 5, int minWidth = 5, int minHeight = 5, float Overlapping = 0.3f)
        {
            //grayBin._Not();
            //using var cleanUpImage = CleanUp(grayBin, maxWidth, maxHeight);
            //cleanUpImage._Not();
            using var dilatedImage = new Image<Gray, byte>(grayBin.Size);
            CvInvoke.Erode(grayBin, dilatedImage, Mat.Ones(KernelSizeY, KernelSizeX, Emgu.CV.CvEnum.DepthType.Cv8U, 1), new Point(-1, -1), Interations, Emgu.CV.CvEnum.BorderType.Constant, new MCvScalar(255, 255, 255));
            dilatedImage._Not();
            using var contours = new VectorOfVectorOfPoint();
            CvInvoke.FindContours(dilatedImage, contours, null, Emgu.CV.CvEnum.RetrType.External, Emgu.CV.CvEnum.ChainApproxMethod.ChainApproxSimple);
            int count = contours.Size;
            var rects = new List<Rectangle?>();
            for (int i = 1; i < count; i++)
            {
                using var contour = contours[i];
                Rectangle rect = CvInvoke.BoundingRectangle(contour);
                if (rect.Width <= 2 || rect.Height <= 2 ||
                  rect.Width / (float)grayBin.Width > 0.9 ||
                  rect.Height / (float)grayBin.Height > 0.9
                  ) continue;
                rects.Add(rect);
            }
            rects = rects.OrderByDescending(x => x.Value.Width * x.Value.Height).ToList();

            for (int i = 0; i < rects.Count(); i++)
            {
                if (rects[i] == null) continue;
                var rectI = rects[i].Value;
                for (int j = i + 1; j < rects.Count(); j++)
                {
                    if (rects[j] == null) continue;
                    var rectJ = rects[j].Value;
                    if (!rectI.IntersectsWith(rectJ)) continue;
                    var interSection = Rectangle.Intersect(rectI, rectJ);
                    var areaI = rectI.Width * rectI.Height;
                    var areaJ = rectJ.Width * rectJ.Width;
                    if (interSection.Width * interSection.Height / (float)Math.Min(areaJ, areaI) > Overlapping)
                    {
                        var x = Math.Min(rectI.X, rectJ.X);
                        var y = Math.Min(rectI.Y, rectJ.Y);
                        var right = Math.Max(rectI.Right, rectJ.Right);
                        var bottom = Math.Max(rectI.Bottom, rectJ.Bottom);
                        rects[i] = new Rectangle(
                            x,
                            y,
                            Math.Abs(right - x),
                            Math.Abs(bottom - y)
                            );
                        rects[j] = null;
                        i = 0;
                    }

                }
            }

            return rects.Where(r => r?.Width >= minWidth && r?.Height >= minHeight).Select(x => x.Value);
        }




    }
}
