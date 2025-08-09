using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Transpro.Models
{


    internal class NewImage
    {
        public enum PixelFormat { Bgra, Gray, Binary, Bgr };

        public byte[] Image { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }


        public NewImage(byte[] tImage, int tWidth, int tHeight)
        {
            this.Image = tImage;
            this.Width = tWidth;
            this.Height = tHeight;
        }

        public NewImage(int tWidth, int tHeight)
        {
            this.Width = tWidth; this.Height = tHeight;
            this.Image = new byte[4 * tWidth * tHeight];
            for (int i = this.Image.Length - 1; i >= 0; i--)
                this.Image[i] = 255;
        }

        public NewImage(byte[,] timage)
        {
            this.Width = timage.GetLength(0);
            this.Height = timage.GetLength(1);
            this.Image = new byte[4 * this.Width * Height];
            int stride = 4 * this.Width;
            for (int y = 0; y < this.Height; y++)
            {
                for (int x = 0; x < this.Width; x++)
                {
                    this.Image[4 * x + y * stride] = timage[x, y];
                    this.Image[4 * x + y * stride + 1] = timage[x, y];
                    this.Image[4 * x + y * stride + 2] = timage[x, y];
                    this.Image[4 * x + y * stride + 3] = 255;

                }
            }

        }

        public NewImage(bool[,] timage)
        {
            this.Width = timage.GetLength(0);
            this.Height = timage.GetLength(1);
            this.Image = new byte[4 * this.Width * Height];
            int stride = 4 * this.Width;
            for (int y = 0; y < this.Height; y++)
            {
                for (int x = 0; x < this.Width; x++)
                {
                    this.Image[4 * x + y * stride] = (timage[x, y]) ? (byte)0 : (byte)255;
                    this.Image[4 * x + y * stride + 1] = (timage[x, y]) ? (byte)0 : (byte)255;
                    this.Image[4 * x + y * stride + 2] = (timage[x, y]) ? (byte)0 : (byte)255;
                    this.Image[4 * x + y * stride + 3] = 255;

                }
            }

        }



        public void SaveTif(string FileName)
        {
            BitmapSource test = BitmapSource.Create(this.Width, this.Height, 96, 96, PixelFormats.Bgra32, null, this.Image, 4 * Width);
            TiffBitmapEncoder enc = new TiffBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(test));
            var fs = new FileStream(FileName, FileMode.Create);
            enc.Save(fs);
            fs.Close();
        }

        public static NewImage LoadTif(string FileName)
        {
            FormatConvertedBitmap myFC = new FormatConvertedBitmap();
            TiffBitmapDecoder dec = new TiffBitmapDecoder(new Uri(FileName, UriKind.Relative), BitmapCreateOptions.None, BitmapCacheOption.Default);
            myFC.BeginInit();
            myFC.Source = dec.Frames[0];
            myFC.DestinationFormat = PixelFormats.Bgr32;
            myFC.EndInit();
            return new NewImage(myFC, PixelFormat.Bgra);
        }

        public NewImage Copy()
        {
            byte[] copyimage = new byte[Image.Length];
            for (int i = 0; i < Image.Length; i++)
                copyimage[i] = Image[i];
            return new NewImage(copyimage, Width, Height);
        }

        public BitmapSource GetBitmapSource()
        {
            return BitmapSource.Create(this.Width, this.Height, 96, 96, PixelFormats.Bgra32, null, this.Image, 4 * Width);
        }

        public NewImage(BitmapSource image, PixelFormat mypixelformat)
        {
            this.Width = image.PixelWidth;
            this.Height = image.PixelHeight;
            int s = (mypixelformat == PixelFormat.Bgra) ? 4 : 1;
            this.Image = new byte[s * Width * Height];
            int stride = s * Width;
            image.CopyPixels(Image, stride, 0);
        }



        public NewImage(Image<Bgra, Byte> image)
        {
            this.Width = image.Width; this.Height = image.Height;
            int stride = 4 * image.Width;
            this.Image = new byte[stride * image.Height];
            for (int y = image.Height - 1; y >= 0; y--)
            {
                for (int x = image.Width - 1; x >= 0; x--)
                {
                    for (int k = 0; k <= 3; k++)
                    {
                        this.Image[4 * x + k + y * stride] = image.Data[y, x, k];
                    }
                }
            }

        }

        public NewImage(Image<Bgr, Byte> image)
        {
            this.Width = image.Width; this.Height = image.Height;
            int stride = 4 * image.Width;
            this.Image = new byte[stride * image.Height];
            for (int y = image.Height - 1; y >= 0; y--)
            {
                for (int x = image.Width - 1; x >= 0; x--)
                {
                    for (int k = 0; k <= 2; k++)
                    {
                        this.Image[4 * x + k + y * stride] = image.Data[y, x, k];
                    }
                    this.Image[4 * x + 3 + y * stride] = 255;
                }
            }

        }

        public NewImage(Image<Gray, Byte> image)
        {
            this.Width = image.Width; this.Height = image.Height;
            int stride = 4 * image.Width;
            this.Image = new byte[stride * image.Height];
            for (int y = image.Height - 1; y >= 0; y--)
            {
                for (int x = image.Width - 1; x >= 0; x--)
                {
                    for (int k = 0; k <= 2; k++)
                    {
                        this.Image[4 * x + k + y * stride] = image.Data[y, x, 0];
                    }
                    this.Image[4 * x + 3 + y * stride] = 255;
                }
            }

        }

        public NewImage() { }
    }

}
