using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro
{
    public static class ImageFunctions
    {
        public static Image<Gray, byte> CleanUp(Image<Gray, byte> OriginalImg, int maxWidth, int maxHeight)
        {
            using var contours = new VectorOfVectorOfPoint();
            CvInvoke.FindContours(OriginalImg, contours, null, Emgu.CV.CvEnum.RetrType.External, Emgu.CV.CvEnum.ChainApproxMethod.ChainApproxSimple);
            int count = contours.Size;
            var rects = new List<Rectangle>();
            for (int i = 0; i < count; i++)
            {
                using var contour = contours[i];
                Rectangle rect = CvInvoke.BoundingRectangle(contour);
                if (rect.Width <= maxWidth || rect.Height <= maxHeight ||
                    rect.Width / (float)OriginalImg.Width > 0.9 ||
                    rect.Height / (float)OriginalImg.Height > 0.9
                    ) continue;

                rects.Add(rect);
            }
            var resultImg = new Image<Gray, byte>(OriginalImg.Size);
            resultImg.SetZero();
            foreach (var r in rects)
            {
                for (int y = r.Y; y < r.Bottom; y++)
                {
                    for (int x = r.X; x < r.Right; x++)
                    {

                        if (OriginalImg.Data[y, x, 0] > 0)
                            resultImg.Data[y, x, 0] = OriginalImg.Data[y, x, 0] = 255;
                    }
                }
            }

            return resultImg;
        }

        public static Image<Gray, byte> CleanUp2(Image<Gray, byte> OriginalImage, int maxWidth, int maxHeight)
        {
            using var contours = new VectorOfVectorOfPoint();
            using var OriginalImg = OriginalImage.Clone();
            CvInvoke.FindContours(OriginalImg, contours, null, Emgu.CV.CvEnum.RetrType.External, Emgu.CV.CvEnum.ChainApproxMethod.ChainApproxSimple);
            int count = contours.Size;
            var rects = new List<Rectangle>();
            for (int i = 0; i < count; i++)
            {
                using var contour = contours[i];
                Rectangle rect = CvInvoke.BoundingRectangle(contour);
                if (rect.Width <= maxWidth || rect.Height <= maxHeight ||
                   rect.Width / (float)OriginalImg.Width > 0.9 ||
                   rect.Height / (float)OriginalImg.Height > 0.9
                   ) continue;
                rects.Add(rect);
            }
            var resultImg = new Image<Gray, byte>(OriginalImg.Size);
            resultImg.SetZero();
            foreach (var r in rects)
            {
                for (int y = r.Y; y < r.Bottom; y++)
                {
                    for (int x = r.X; x < r.Right; x++)
                    {
                        if (OriginalImg.Data[y, x, 0] > 0)
                            resultImg.Data[y, x, 0] = OriginalImg.Data[y, x, 0];

                    }
                }
            }

            return resultImg;
        }

        public static void CleanUp(ref Image<Gray, byte> OriginalImage, int maxWidth, int maxHeight, Rectangle[] Rows)
        {
            foreach (var row in Rows)
            {
                using var rowImg = OriginalImage.GetSubRect(row);
                using var rowImgClean = CleanUp2(rowImg, maxWidth, maxHeight);
                for (int x = row.X; x < row.Right; x++)
                {
                    for (int y = row.Y; y < row.Bottom; y++)
                    {
                        OriginalImage.Data[y, x, 0] = rowImgClean.Data[y - row.Y, x - row.X, 0];
                    }
                }

            }
        }

        public static List<Rectangle> GetConnectedComponents(Image<Gray, byte> Img, int minWidth = 5, int minHeight = 5)
        {
            using var contours = new VectorOfVectorOfPoint();
            CvInvoke.FindContours(Img, contours, null, Emgu.CV.CvEnum.RetrType.External, Emgu.CV.CvEnum.ChainApproxMethod.ChainApproxSimple);
            int count = contours.Size;
            var rects = new List<Rectangle>();
            for (int i = 0; i < count; i++)
            {
                using var contour = contours[i];
                Rectangle rect = CvInvoke.BoundingRectangle(contour);
                if (rect.Width <= minWidth || rect.Height <= minHeight
                 ) continue;
                rects.Add(rect);
            }
            return rects;
        }

        public static Rectangle SmartResize(Image<Gray, byte> Image, Rectangle OriginalRect)
        {
            int newY = OriginalRect.Y;
            for (int y = OriginalRect.Y; y < OriginalRect.Bottom; y++)
            {
                for (int x = OriginalRect.X; x < OriginalRect.Right; x++)
                {
                    if (Image.Data[y, x, 0] == 0)
                    {
                        newY = y;
                        goto exitLoopY;
                    }
                }
            }
        exitLoopY:
            int newX = OriginalRect.X;
            for (int x = OriginalRect.X; x < OriginalRect.Right; x++)
            {
                for (int y = OriginalRect.Y; y < OriginalRect.Bottom; y++)
                {
                    if (Image.Data[y, x, 0] == 0)
                    {
                        newX = x;
                        goto exitLoopX;
                    }

                }
            }
        exitLoopX:
            int newBottom = OriginalRect.Bottom - 1;
            for (int y = OriginalRect.Bottom - 1; y > OriginalRect.Y; y--)
            {
                for (int x = OriginalRect.X; x < OriginalRect.Right; x++)
                {
                    if (Image.Data[y, x, 0] == 0)
                    {
                        newBottom = y;
                        goto exitLoopBottom;
                    }
                }
            }
        exitLoopBottom:
            int newRight = OriginalRect.Right - 1;
            for (int x = OriginalRect.Right - 1; x > OriginalRect.X; x--)
            {
                for (int y = OriginalRect.Y; y < OriginalRect.Bottom; y++)
                {
                    if (Image.Data[y, x, 0] == 0)
                    {
                        newRight = x;
                        goto exitLoopRight;
                    }

                }
            }
        exitLoopRight:
            return new Rectangle(newX, newY, newRight - newX, newBottom - newY);

        }
    }
}
