using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.Binarization
{
    public class GPP
    {
        public Image<Gray, byte> Apply(Image<Bgr, byte> origImage)
        {
            using Image<Gray, byte> grayImg = origImage.Convert<Gray, byte>();
            Image<Gray, byte> binGrayImg = ExecuteGpp(grayImg);
            Debug.SaveImage(ref binGrayImg, "binarization");
            return binGrayImg;
        }

        private Image<Gray, byte> ExecuteGpp(Image<Gray, byte> ImOr)
        {
            //Previous Global Parameters
            int Ix = ImOr.Width;
            int Iy = ImOr.Height;
            //int KStep = ImOr.widthStep;


            //params
            int dW = Math.Min(Ix - 2, Math.Min(30, Iy - 2)); //= 15;

            float k = 2; //= 1;
            k /= 10;
            int R = 128;
            float q = 1 / 1.7f; //(float)1/1.6;
            float p1 = 0.5f;
            float p2 = 0.7f; //0.8;
            int upsampling = 1;
            int dW1 = Math.Min(Ix - 1, Math.Min(20, Iy - 1));

            var RH = new int[256];
            var GH = new int[256];
            var BH = new int[256];
            byte I, I1;
            int pix, gray, gray2, TH, graygray, pix1 = 0, gray1 = 0;
            int ydWIx, ydW_1Ix, ydW1Ix, ydW1_1Ix;
            float m, s;
            int d;
            int d2;

            float a;
            float b;
            //int xx;
            float aa, bb, cc, dd;
            //int y1 ;


            for (int i = 0; i < 256; i++)
            {
                RH[i] = 0;
                GH[i] = 0;
                BH[i] = 0;
            }

            //int IX_pix, IX_gray, IX_graygray, IX_pix1, IX_gray1, IX_graygray1;

            Image<Gray, byte> IMAGE = ImOr.Convert<Gray, byte>();
            var IMAGE2 = new Image<Gray, byte>(Ix, Iy);
            Image<Gray, byte> IMAGE11 = ImOr.Convert<Gray, byte>();


            var IX_pix = new int[Ix + 1];
            var IX_gray = new int[Ix + 1];

            var IX_graygray = new int[Ix + 1];
            var IX_pix1 = new int[Ix + 1];
            var IX_gray1 = new int[Ix + 1];
            var IX_graygray1 = new int[Ix + 1];


            //1st step
            for (int y = 0; y < Iy; y++)
            {
                ydWIx = y + dW;
                ydW_1Ix = y - dW - 1;
                if (ydWIx >= Iy)
                {
                    ydWIx = Iy - 1;
                    ydW_1Ix = ydWIx - 1;
                }
                if (y == 0)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        pix = 0;
                        gray = 0;
                        gray2 = 0;
                        for (int iy = 0; iy <= dW; iy++)
                        {
                            I = IMAGE.Data[iy, x, 0];
                            gray += I;
                            gray2 += I * I;
                        }
                        pix += dW + 1;
                        IX_pix[x] = pix;
                        IX_gray[x] = gray;
                        IX_graygray[x] = gray2;
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                        IX_graygray1[x] = IX_graygray[x];
                    }
                }
                else if (y <= dW)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        I = IMAGE.Data[ydWIx, x, 0];
                        IX_pix[x] = IX_pix1[x] + 1;
                        IX_gray[x] = IX_gray1[x] + I;
                        IX_graygray[x] = IX_graygray1[x] + I * I;
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                        IX_graygray1[x] = IX_graygray[x];
                    }
                }
                else if (y <= Iy - 1 - dW)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        I = IMAGE.Data[ydWIx, x, 0];
                        I1 = IMAGE.Data[ydW_1Ix, x, 0];
                        IX_pix[x] = IX_pix1[x];
                        IX_gray[x] = IX_gray1[x] + I - I1;
                        ;
                        IX_graygray[x] = IX_graygray1[x] + I * I - I1 * I1;
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                        IX_graygray1[x] = IX_graygray[x];
                    }
                }
                else
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        I = IMAGE.Data[ydW_1Ix, x, 0];
                        IX_pix[x] = IX_pix1[x] - 1;
                        IX_gray[x] = IX_gray1[x] - I;
                        IX_graygray[x] = IX_graygray1[x] - I * I;
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                        IX_graygray1[x] = IX_graygray[x];
                    }
                }

                pix1 = 0;
                gray1 = 0;
                int graygray1 = 0;
                for (int x = 0; x < Ix; x++)
                {
                    int localX = x + dW;
                    if (localX >= Ix) localX = Ix - 1;

                    if (x == 0)
                    {
                        pix = 0;
                        gray = 0;
                        graygray = 0;
                        for (int ix = 0; ix <= dW; ix++)
                        {
                            pix += IX_pix[ix];
                            gray += IX_gray[ix];
                            graygray += IX_graygray[ix];
                        }
                    }
                    else if (x <= dW)
                    {
                        pix = pix1 + IX_pix[localX];
                        gray = gray1 + IX_gray[localX];
                        graygray = graygray1 + IX_graygray[localX];
                    }
                    else if (x <= Ix - 1 - dW)
                    {
                        pix = pix1 + IX_pix[localX] - IX_pix[x - dW - 1];
                        gray = gray1 + IX_gray[localX] - IX_gray[x - dW - 1];
                        graygray = graygray1 + IX_graygray[localX] - IX_graygray[x - dW - 1];
                    }
                    else
                    {
                        pix = pix1 - IX_pix[x - dW - 1];
                        gray = gray1 - IX_gray[x - dW - 1];
                        graygray = graygray1 - IX_graygray[x - dW - 1];
                    }

                    pix1 = pix;
                    gray1 = gray;
                    graygray1 = graygray;

                    m = gray / pix;
                    s = (float)Math.Sqrt(Math.Abs((float)(pix * graygray - gray * gray) / (pix * (pix - 1))));

                    TH = (int)(m * (1 - k * (1 - s / R)));
                    //if (TH<ThrMin) TH=ThrMin;
                    IMAGE2.Data[y, x, 0] = (IMAGE.Data[y, x, 0] >= TH) ? (byte)255 : (byte)0;
                }
            }

            //Interpolation

            for (int y = 0; y < Iy; y++)
            {
                ydW1Ix = y + dW1;
                ydW1_1Ix = y - dW1 - 1;
                if (ydW1Ix >= Iy)
                {
                    ydW1Ix = Iy - 1;
                    ydW1_1Ix = ydW1Ix - 1;
                }
                if (y == 0)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        pix = 0;
                        gray = 0;
                        for (int iy = 0; iy <= dW1; iy++)
                        {
                            if (IMAGE2.Data[iy, x, 0] == 255)
                            {
                                pix++;
                                gray += IMAGE.Data[iy, x, 0];
                            }
                        }
                        IX_pix[x] = pix;
                        IX_gray[x] = gray;
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                    }
                }
                else if (y <= dW1)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        if (IMAGE2.Data[ydW1Ix, x, 0] == 255)
                        {
                            IX_pix[x] = IX_pix1[x] + 1;
                            IX_gray[x] = IX_gray1[x] + IMAGE.Data[ydW1Ix, x, 0];
                        }
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                    }
                }
                else if (y <= Iy - 1 - dW1)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        IX_pix[x] = IX_pix1[x];
                        IX_gray[x] = IX_gray1[x];

                        if (IMAGE2.Data[ydW1Ix, x, 0] == 255)
                        {
                            IX_pix[x]++;
                            IX_gray[x] += IMAGE.Data[ydW1Ix, x, 0];
                        }
                        if (IMAGE2.Data[ydW1_1Ix, x, 0] == 255)
                        {
                            IX_pix[x]--;
                            IX_gray[x] -= IMAGE.Data[ydW1_1Ix, x, 0];
                        }

                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                    }
                }
                else
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        if (IMAGE2.Data[ydW1_1Ix, x, 0] == 255)
                        {
                            IX_pix[x] = IX_pix1[x] - 1;
                            IX_gray[x] = IX_gray1[x] - IMAGE.Data[ydW1_1Ix, x, 0];
                        }
                        IX_pix1[x] = IX_pix[x];
                        IX_gray1[x] = IX_gray[x];
                    }
                }

                for (int x = 0; x < Ix; x++)
                {
                    pix = pix1;
                    gray = gray1;
                    if (x == 0)
                    {
                        pix = 0;
                        gray = 0;
                        for (int ix = 0; ix <= dW1; ix++)
                        {
                            pix += IX_pix[ix];
                            gray += IX_gray[ix];
                        }
                    }
                    else if (x <= dW1)
                    {
                        if ((x + dW1) > Ix) continue;
                        pix = pix1 + IX_pix[x + dW1];
                        gray = gray1 + IX_gray[x + dW1];
                    }
                    else if (x <= Ix - 1 - dW1)
                    {
                        pix = pix1 + IX_pix[x + dW1] - IX_pix[x - dW1 - 1];
                        gray = gray1 + IX_gray[x + dW1] - IX_gray[x - dW1 - 1];
                    }
                    else
                    {
                        pix = pix1 - IX_pix[x - dW1 - 1];
                        gray = gray1 - IX_gray[x - dW1 - 1];
                    }

                    pix1 = pix;
                    gray1 = gray;

                    //NEW
                    if (pix == 0)
                        IMAGE11.Data[y, x, 0] = 255;
                    else
                        IMAGE11.Data[y, x, 0] =
                            (byte)(IMAGE2.Data[y, x, 0] == 0 ? (float)gray / pix : IMAGE.Data[y, x, 0]);
                }
            }

            //Thresholding

            long PixFor = 0;
            long D = 0, D1 = 0, D2 = 0;
            var Hist = new int[256];
            for (int i = 0; i < 256; i++) Hist[i] = 0;

            for (int y = 0; y < Iy; y++)
            {
                for (int x = 0; x < Ix; x++)
                {
                    I = IMAGE.Data[y, x, 0];
                    I1 = IMAGE11.Data[y, x, 0];
                    if (IMAGE2.Data[y, x, 0] == 0 && I1 > I)
                    {
                        PixFor++;
                        D = D + I1 - I;
                        D1 = D1 + I;
                        D2 = D2 + I1;
                        Hist[I]++;
                    }
                }
            }
            D = PixFor == 0 ? 0 : D / PixFor;
            D1 = PixFor == 0 ? 0 : D1 / PixFor;
            D2 = PixFor == 0 ? 0 : D2 / PixFor;

            long HistMax = 0;
            int H = 0;

            for (int i = 0; i < 256; i++)
            {
                if (Hist[i] > HistMax)
                {
                    HistMax = Hist[i];
                    H = i;
                }
            }
            H += 5;

            d = (int)D;
            d2 = (int)D2;

            a = (d * (p2 - 1)) / (d2 * q * (p1 - 1));
            b = (d * (p1 - p2)) / (q * (p1 - 1));
            aa = q * d * (1 - p2);
            bb = -(2 * (1 + p1)) / (1 - p1);
            cc = p2 * d * q;
            dd = -4 / (d2 * (1 - p1));

            TH = (int)(D * 0.4);
            if (upsampling == 1)
            {
                for (int y = 0; y < Iy; y++)
                {
                    for (int x = 0; x < Ix; x++)
                    {
                        if (IMAGE2.Data[y, x, 0] == 0)
                        {
                            TH = (int)(aa / (1 + Math.Exp(dd * IMAGE.Data[y, x, 0] - bb)) + cc);

                            if (IMAGE11.Data[y, x, 0] - IMAGE.Data[y, x, 0] > TH)
                            {
                                IMAGE2.Data[y, x, 0] = 0; //cc
                            }
                            else
                            {
                                IMAGE2.Data[y, x, 0] = 255; //cc
                            }
                        }
                        else
                        {
                            IMAGE2.Data[y, x, 0] = 255; //cc
                        }
                    }
                }
            }

            IMAGE.Dispose();
            IMAGE11.Dispose();
            return IMAGE2;
        }
    }
}
