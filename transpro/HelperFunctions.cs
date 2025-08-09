using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using System.Xml.Serialization;
using Transpro.Models;
using Brush = System.Drawing.Brush;
using Color = System.Windows.Media.Color;
using Pen = System.Drawing.Pen;
using Point = System.Drawing.Point;

namespace Transpro
{
    internal static class HelperFunctions
    {
        // <summary>
        /// Delete a GDI object
        /// </summary>
        /// <param name="o">The poniter to the GDI object to be deleted</param>
        /// <returns></returns>
        [DllImport("gdi32")]
        private static extern int DeleteObject(IntPtr o);

        /// <summary>
        ///     Convert an IImage to a WPF BitmapSource. The result can be used in the Set Property of Image.Source
        /// </summary>
        /// <param name="image">The Emgu CV Image</param>
        /// <returns>The equivalent BitmapSource</returns>
        public static BitmapSource ToBitmapSource(Image<Bgra, byte> image)
        {
            if (image == null) return null;
            return ToBitmapSource(new NewImage(image));

            /*using (System.Drawing.Bitmap source = image.Bitmap)
            {
                IntPtr ptr = source.GetHbitmap(); //obtain the Hbitmap

                BitmapSource bs = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                    ptr,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());

                DeleteObject(ptr); //release the HBitmap
                return bs;
            }*/
        }

        public static BitmapSource ToBitmapSource(NewImage image)
        {
            return BitmapSource.Create(image.Width, image.Height, 96, 96, System.Windows.Media.PixelFormats.Bgra32, null, image.Image,
                4 * image.Width);
        }

        public static T DeserializeFromXML<T>(string xmlFilename) where T : class
        {
            T result = null;
            var xmlser = new XmlSerializer(typeof(T));
            using (TextReader tr = new StreamReader(xmlFilename, Encoding.UTF8))
                result = xmlser.Deserialize(tr) as T;
            return result;
        }

        public static void SerializeToXML<T>(T PAGEFormatInfo, string xmlFilename, bool disableNamespaces = false)
        {
            var xmlser = new XmlSerializer(typeof(T));
            if (disableNamespaces)
            {
                var ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                using (TextWriter tw = new StreamWriter(xmlFilename, false, Encoding.UTF8))
                    xmlser.Serialize(tw, PAGEFormatInfo, ns);
            }
            else
            {
                using (TextWriter tw = new StreamWriter(xmlFilename, false, Encoding.UTF8))
                    xmlser.Serialize(tw, PAGEFormatInfo);
            }

        }

        public static BitmapSource ToBitmapSource(Bitmap image)
        {
            return Imaging.CreateBitmapSourceFromHBitmap(
                image.GetHbitmap(),
                IntPtr.Zero,
                Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());
        }

        public static Bitmap ToBitmap(BitmapSource image)
        {
            var myimage = new NewImage(image, NewImage.PixelFormat.Bgra);
            Bitmap r_image;
            unsafe
            {
                fixed (byte* pBits = myimage.Image)
                {
                    var ptr = new IntPtr(pBits);

                    r_image = new Bitmap(
                        image.PixelWidth, image.PixelHeight, 4 * image.PixelWidth,
                        System.Drawing.Imaging.PixelFormat.Format32bppArgb, ptr);
                }
            }
            return r_image;
        }

        public static void GetRects(List<Point[]> thePoints, ref List<Rectangle> Rects)
        {
            //List<System.Drawing.Rectangle> Rects = new List<System.Drawing.Rectangle>();
            foreach (var p in thePoints)
            {
                int x1 = p[0].X;
                int y1 = p[0].Y;
                int x2 = p[0].X;
                int y2 = p[0].Y;
                for (int i = 1; i < p.Length; i++)
                {
                    if (x1 > p[i].X) x1 = p[i].X;
                    if (y1 > p[i].Y) y1 = p[i].Y;
                    if (x2 < p[i].X) x2 = p[i].X;
                    if (y2 < p[i].Y) y2 = p[i].Y;
                }
                Rects.Add(new Rectangle(x1, y1, x2 - x1 + 1, y2 - y1 + 1));
            }
        }

        public static BitmapSource CreateImage(float[,] imagemap)
        {
            var myImage = new NewImage
            {
                Width = imagemap.GetLength(0),
                Height = imagemap.GetLength(1)
            };
            myImage.Image = new byte[myImage.Width * myImage.Height * 4];
            int stride = 4 * myImage.Width;
            int pos;
            byte value;
            for (int y = 0; y < myImage.Height; y++)
            {
                for (int x = 0; x < myImage.Width; x++)
                {
                    pos = 4 * x + y * stride;
                    value = (byte)Math.Round(imagemap[x, y] * 255);
                    myImage.Image[pos] = value;
                    myImage.Image[pos + 1] = value;
                    myImage.Image[pos + 2] = value;
                    myImage.Image[pos + 3] = 255;
                }
            }
            return ToBitmapSource(myImage);
        }

        public static void DrawImage(float[,] imagemap, ref Image<Gray, byte> tImage, Blob b)
        {
            //var binmap = Features.eLBP.GetBinaryMap(imagemap, 0.8f, 0.4f);

            for (int y = b.height - 1; y >= 0; y--)
            {
                for (int x = b.width - 1; x >= 0; x--)
                {
                    tImage.Data[b.Y + y, b.X + x, 0] = (byte)Math.Round(imagemap[x, y] * 255);
                    // binmap[x, y]  ? (byte)255 : (byte)0;
                }
            }
        }

        public static NewImage CreateImage(bool[,] imagemap)
        {
            var myImage = new NewImage
            {
                Width = imagemap.GetLength(0),
                Height = imagemap.GetLength(1)
            };
            myImage.Image = new byte[myImage.Width * myImage.Height * 4];
            int stride = 4 * myImage.Width;
            int pos;
            byte value;
            for (int y = 0; y < myImage.Height; y++)
            {
                for (int x = 0; x < myImage.Width; x++)
                {
                    pos = 4 * x + y * stride;
                    value = (byte)((imagemap[x, y]) ? 255 : 0);
                    myImage.Image[pos] = value;
                    myImage.Image[pos + 1] = value;
                    myImage.Image[pos + 2] = value;
                    myImage.Image[pos + 3] = 255;
                }
            }
            return myImage;
        }

        public static float MaxValue(float[,] FMap)
        {
            float MaxValue = 0;
            for (int y = FMap.GetLength(1) - 2; y > 0; y--)
            {
                for (int x = FMap.GetLength(0) - 2; x > 0; x--)
                {
                    if (MaxValue < FMap[x, y]) MaxValue = FMap[x, y];
                }
            }
            return MaxValue;
        }

        public static int MaxValue(int[,] FMap)
        {
            int MaxValue = 0;
            for (int y = FMap.GetLength(1) - 2; y > 0; y--)
            {
                for (int x = FMap.GetLength(0) - 2; x > 0; x--)
                {
                    if (MaxValue < FMap[x, y]) MaxValue = FMap[x, y];
                }
            }
            return MaxValue;
        }

        public static Bitmap ToBitmap(NewImage image)
        {
            Bitmap r_image;
            unsafe
            {
                fixed (byte* pBits = image.Image)
                {
                    var ptr = new IntPtr(pBits);

                    r_image = new Bitmap(
                        image.Width, image.Height, 4 * image.Width, System.Drawing.Imaging.PixelFormat.Format32bppArgb,
                        ptr);
                }
            }
            return r_image;
        }

        //public static Mat ToIImage(NewImage image, NewImage.PixelFormat mypixelformat = NewImage.PixelFormat.Bgra)
        //{
        //    //BitmapSource mybit = BitmapSource.Create(image.width, image.height, 96, 96, NewImage.PixelFormat.Bgra32, null, image.Image, 4 * image.width);
        //    //return ToIImage(mybit);
        //    int s = 0;
        //    switch (mypixelformat)
        //    {
        //        case NewImage.PixelFormat.Bgra:
        //            s = 4;
        //            break;
        //        case NewImage.PixelFormat.Gray:
        //        case NewImage.PixelFormat.Binary:
        //            s = 1;
        //            break;
        //        case NewImage.PixelFormat.Bgr:
        //            s = 3;
        //            break;
        //    }
        //    int stride = 4 * image.Width;
        //    var data = new byte[image.Height, image.Width, s];
        //    for (int y = image.Height - 1; y >= 0; y--)
        //    {
        //        for (int x = image.Width - 1; x >= 0; x--)
        //        {
        //            for (int k = 0; k <= s - 1; k++)
        //            {
        //                data[y, x, k] = image.Image[4 * x + k + y * stride];
        //            }
        //        }
        //    }
        //    Mat _return = null;

        //    switch (mypixelformat)
        //    {
        //        case NewImage.PixelFormat.Bgra:
        //            _return = new Mat( new Image<Bgra, byte>(data);
        //            break;
        //        case NewImage.PixelFormat.Gray:
        //        case NewImage.PixelFormat.Binary:
        //            _return = new Image<Gray, byte>(data);
        //            break;
        //        case NewImage.PixelFormat.Bgr:
        //            _return = new Image<Bgr, byte>(data);
        //            break;
        //    }

        //    return _return;
        //}

        public static Image<Bgra, byte> ToImageBgra(NewImage image)
        {
            int s = 4;
            int stride = 4 * image.Width;
            var data = new byte[image.Height, image.Width, s];
            for (int y = image.Height - 1; y >= 0; y--)
            {
                for (int x = image.Width - 1; x >= 0; x--)
                {
                    for (int k = 0; k <= s - 1; k++)
                    {
                        data[y, x, k] = image.Image[4 * x + k + y * stride];
                    }
                }
            }
            return new Image<Bgra, byte>(data);
        }


        public static void SaveImage(string FullFilename, NewImage mImage)
        {
            SaveImage(FullFilename, mImage.Image, mImage.Width, mImage.Height);
        }

        public static void SaveImage(string FullFilename, byte[] SourceImage, int Width, int Height)
        {
            var test = BitmapSource.Create(Width, Height, 96, 96, PixelFormats.Bgra32, null, SourceImage,
                4 * Width);
            var enc = new BmpBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(test));
            var fs = new FileStream(FullFilename, FileMode.Create);
            enc.Save(fs);
            fs.Close();
        }


        public static void SaveImage(string FullFilename, BitmapSource Image)
        {
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(Image));
            var fs = new FileStream(FullFilename, FileMode.Create);
            enc.Save(fs);
            fs.Close();
        }

        public static void DrawFillPolyGon(Point[] points, ref Bitmap timage, int tColor)
        {
            Graphics g = Graphics.FromImage(timage);
            System.Drawing.Brush mybrush = new SolidBrush(System.Drawing.Color.FromArgb(tColor, tColor, tColor));
            g.FillPolygon(mybrush, points);
            var mypen = new System.Drawing.Pen(mybrush);
            g.DrawPolygon(mypen, points);
            g.Dispose();
        }






        public static Image<Bgra, Byte> DrawBlobs(List<Rectangle> blobs, Image<Bgra, Byte> Image, Color tColor)
        {
            foreach (System.Drawing.Rectangle b in blobs)
            {
                Image.Draw(new System.Drawing.Rectangle(b.X, b.Y, b.Width, b.Height), new Bgra(tColor.B, tColor.G, tColor.R, 255),
                    3);
            }
            return Image;
        }

        public static NewImage ExtractBlobs(List<Blob> blobs, int width, int height)
        {
            var myimage = new NewImage(width, height);
            int stride = 4 * width;
            foreach (Blob b in blobs)
            {
                for (int x = b.X; x < b.Right; x++)
                {
                    for (int y = b.Y; y < b.Bottom; y++)
                    {
                        if (b.BlobArray[x - b.X, y - b.Y])
                        {
                            myimage.Image[4 * x + y * stride] = 0;
                            myimage.Image[4 * x + y * stride + 1] = 0;
                            myimage.Image[4 * x + y * stride + 2] = 0;
                            //myimage.Image[4 * x + y * stride + 3] = 0;
                        }
                    }
                }
            }
            return myimage;
        }


        /* public static BitmapSource DrawBlobs(List<Blob> blobs, BitmapSource Image, System.Windows.Media.Color tColor)
        {
            var emgu_image = ToIImage(Image) as Image<Bgra, Byte>;
            return ToBitmapSource(DrawBlobs(blobs, emgu_image, tColor));
        }*/

        public static void RemoveBlobs(List<Blob> blobs, ref NewImage myimage)
        {
            int stride = 4 * myimage.Width;
            foreach (Blob b in blobs)
            {
                for (int x = b.X; x < b.Right; x++)
                {
                    for (int y = b.Y; y < b.Bottom; y++)
                    {
                        if (b.BlobArray[x - b.X, y - b.Y])
                        {
                            myimage.Image[4 * x + y * stride] = 255;
                            myimage.Image[4 * x + y * stride + 1] = 255;
                            myimage.Image[4 * x + y * stride + 2] = 255;
                            //myimage.Image[4 * x + y * stride + 3] = 0;
                        }
                    }
                }
            }
        }

        public static void SaveValues(string FullFilename, double[] values)
        {
            Stream fs = new FileStream(FullFilename, FileMode.Create, FileAccess.Write, FileShare.Read);
            TextWriter tw = new StreamWriter(fs, Encoding.ASCII);
            for (int i = 0; i < values.Length; i++)
            {
                tw.WriteLine("{0}:{1}", i + 1, values[i]);
            }
            tw.Close();
            fs.Close();
        }


        public static NewImage ApplyInvert(NewImage SourceImage)
        {
            int stride = 4 * SourceImage.Width;
            int x, y;
            // for each line
            for (y = 0; y < SourceImage.Height; y++)
            {
                // for each pixel
                for (x = 0; x < SourceImage.Width; x++)
                {
                    SourceImage.Image[4 * x + y * stride] = (byte)(255 - SourceImage.Image[4 * x + y * stride]);
                    SourceImage.Image[4 * x + y * stride + 1] = (byte)(255 - SourceImage.Image[4 * x + y * stride + 1]);
                    SourceImage.Image[4 * x + y * stride + 2] = (byte)(255 - SourceImage.Image[4 * x + y * stride + 2]);
                }
            }
            return SourceImage;
        }

        public static NewImage ApplyThreholdBinarization(NewImage SourceImage, int threhold)
        {
            int stride = 4 * SourceImage.Width;
            int x, y;
            // for each line
            for (y = 0; y < SourceImage.Height; y++)
            {
                // for each pixel
                for (x = 0; x < SourceImage.Width; x++)
                {
                    if (SourceImage.Image[4 * x + y * stride] >= threhold)
                    {
                        SourceImage.Image[4 * x + y * stride] = 255;
                        SourceImage.Image[4 * x + y * stride + 1] = 255;
                        SourceImage.Image[4 * x + y * stride + 2] = 255;
                    }
                    else
                    {
                        SourceImage.Image[4 * x + y * stride] = 0;
                        SourceImage.Image[4 * x + y * stride + 1] = 0;
                        SourceImage.Image[4 * x + y * stride + 2] = 0;
                    }
                }
            }
            return SourceImage;
        }


        public static NewImage ApplyGrayscaleRMY(NewImage SourceImage)
        {
            double cr = 0.5, cg = 0.419, cb = 0.081;
            // get width and height
            int stride = 4 * SourceImage.Width;
            int x, y;
            // for each line
            for (y = 0; y < SourceImage.Height; y++)
            {
                // for each pixel
                for (x = 0; x < SourceImage.Width; x++)
                {
                    SourceImage.Image[4 * x + y * stride] =
                        SourceImage.Image[4 * x + y * stride + 1] =
                            SourceImage.Image[4 * x + y * stride + 2] =
                                (byte)
                                    (cb * SourceImage.Image[4 * x + y * stride] + cg * SourceImage.Image[4 * x + 1 + y * stride] +
                                     cr * SourceImage.Image[4 * x + 2 + y * stride]);
                }
            }
            return SourceImage;
        }
    }
}
