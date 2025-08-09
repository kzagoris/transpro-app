using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transpro.Models;

namespace Transpro.Segmentation
{
    class ARLSA
    {
        public IEnumerable<Rectangle> GetSegments(Image<Gray, byte> binImage, double a, double c, double th, int FilteringWidth , int FilteringHeight )
        {
            var mySegm = new MyARLSA
            {
                ARLSA_a = a,
                ARLSA_c = c,
                ARLSA_Th = th,
                FilteringHeight = FilteringHeight,
                FilteringWidth = FilteringWidth
            };
            List<Blob> myFinalBlobs = mySegm.Run(binImage);
            return myFinalBlobs.Select(b => new Rectangle
            {
                X = b.X,
                Y = b.Y,
                Width = b.width,
                Height = b.height
            });
        }

        class MyARLSA
        {
            private NewImage myimage;
            private int[,] CCsLabelsArray;

            public readonly int Lines_Thr = 20;
            public readonly int Lines_MinWidth = 30;
            public readonly int Morph_Closing = 1;
            public double ARLSA_a = 1;
            public double ARLSA_c = 0.7;
            public double ARLSA_Th = 3.5;
            public readonly double Pr = 1.15;
            public int minblobwidth = 15;
            public int FilteringWidth = 5;
            public int FilteringHeight = 5;

            public List<Blob> Run(Image<Gray, byte> BinaryImage)
            {
                myimage = new NewImage(BinaryImage);


                Blob[] initblobs1 = BlobCounter.GetObjectsWithoutArray(HelperFunctions.ApplyInvert(myimage.Copy()));

                int minblobwidth = 15 * (int)Math.Round(initblobs1.Where(x => x.width <= 20).Average(x => x.width));
                //Remove Lines
                var removelines = HelperFunctions.ToImageBgra(myimage.Copy());



                var myFilter = new Filtering(this, FilteringWidth, FilteringHeight);
                myimage = myFilter.FilterOut(new NewImage(removelines));

                NewImage res = DynHorRLA(ARLSA_Th, ARLSA_c, ARLSA_a);

                List<Blob> blobs = BlobCounter.GetObjectsWithArray(HelperFunctions.ApplyInvert(res.Copy())).ToList();

                myFilter.FinalFiltering(blobs, out List<Blob> FinalBlobs, out List<Blob> Rejblobs);
                //HelperFunctions.RemoveBlobs(Rejblobs, ref myimage);
                //FillblobArray(ref FinalBlobs, myimage);
                //List<Blob> FinalBlobs2;

                //    NewImage res2 = HelperFunctions.ExtractBlobs(FinalBlobs, myimage.width, myimage.height);
                //    NewImage res3 = res2.Copy();
                //    //if (EnableDebug) HelperFunctions.DrawBlobs(blobs, HelperFunctions.ToIImage(res2), Colors.Blue).Save("RLSACCS.png");

                //FinalBlobs = FinalBlobs.Where(x => x.width > 10).ToList();
                //    WordDetection(FinalBlobs, minblobwidth, 3, ref res2, res);
                //    FinalBlobs2 = BlobCounter.GetObjectsWithArray(HelperFunctions.ApplyInvert(res2)).Where(b=> b.width > 5 && b.height > 5).ToList();
                //    FillblobArray(ref FinalBlobs2, res3);
                //    //if (EnableDebug) HelperFunctions.SaveImage("WordsBlocks2.bmp", HelperFunctions.DrawBlobs(FinalBlobs2, HelperFunctions.ToBitmapSource(res3), Colors.Blue));
                //    res2 = null; res3 = null;

                myimage = null;
                initblobs1 = null;
                removelines.Dispose();
                myFilter = null;
                res = null;

                blobs = null; Rejblobs = null;
                //return FinalBlobs2; 
                return FinalBlobs;

            }

            public NewImage PLAImage(NewImage CustomImage)
            {
                return DynHorRLA(ARLSA_Th, ARLSA_c, ARLSA_a, CustomImage);
            }

          

           

            private int GetPosofMax(int[] histog)
            {
                if (histog.Length == 0) return 0;
                int pos = 0; int max = histog[pos];
                for (int i = 1; i < histog.Length; i++)
                    if (max < histog[i])
                    {
                        max = histog[i];
                        pos = i;
                    }
                return pos;
            }

            private void XRLSA(int x_c, ref NewImage img, Blob b)
            {
                int number = 0;
                bool start = false;
                int stride = 4 * img.Width;
                // for x
                for (int y = b.Y; y < b.Bottom; y++)
                {
                    for (int x = b.X; x < b.Right; x++)
                    {
                        if (b.BlobArray[x - b.X, y - b.Y] == false)
                        {
                            number++;
                            if (start == false) start = true;
                        }
                        else if (b.BlobArray[x - b.X, y - b.Y])
                        {
                            if (start)
                            {
                                if (number <= x_c)
                                {
                                    for (int i = 1; i <= number; i++)
                                    {
                                        img.Image[4 * (x - i) + y * stride] = 0;
                                        img.Image[4 * (x - i) + y * stride + 1] = 0;
                                        img.Image[4 * (x - i) + y * stride + 2] = 0;
                                    }
                                }
                                start = false;
                                number = 0;
                            }
                        }
                    }

                    start = false;
                    number = 0;
                }
            }


            private int FindThreshold(int[] histog)
            {
                int sum = 0, csum = 0, threshold = 0;
                double m1 = 0, m2 = 0, sb = 0, fmax = -1;
                int n = 0, n1 = 0, n2 = 0;
                for (int k = 0; k < histog.Length; k++)
                {
                    sum += k * histog[k];
                    n += histog[k];
                }

                for (int k = 0; k < histog.Length; k++)
                {
                    n1 += histog[k];
                    if (n1 == 0) continue;
                    n2 = n - n1;
                    if (n == 0) break;
                    csum += k * histog[k];
                    m1 = (double)csum / n1;
                    m2 = (double)(sum - csum) / n2;
                    sb = n1 * n2 * (m1 - m2) * (m1 - m2);
                    if (sb > fmax)
                    {
                        fmax = sb;
                        threshold = k;
                    }
                }

                if (threshold == 0) threshold = histog.Length / 2;
                return threshold;
            }



            private int[] HistogramSpaces(int[] proj)
            {
                int[] histog = new int[proj.Length];
                int min = proj.Min();
                if (min > 0)
                {
                    for (int x = 0; x < proj.Length; x++)
                        proj[x] = proj[x] - min;
                }

                bool start = false;
                int number = 0;
                for (int x = 0; x < proj.Length; x++)
                {
                    if (proj[x] == 0)
                    {
                        number++;
                        if (start == false) start = true;
                    }
                    else
                    {
                        if (start)
                        {
                            histog[number]++;
                            start = false;
                            number = 0;
                        }
                    }
                }

                int psr = histog.Length - 1;
                for (int i = histog.Length - 1; i >= 0; i--)
                    if (histog[i] > 0)
                    {
                        psr = i;
                        break;
                    }

                return histog.Take(psr + 1).ToArray();

            }

            

            private NewImage DynHorRLA(double HeightRatio_th, double overlapping_c, double blockdistance_a, NewImage CustomImage = null)
            {
                //Image<Bgra, byte> myBMP = Image as Image<Bgra, byte>;

                Blob[] myBlobs;
                int I, J, id, id2, K, L, M, bW, bH, Store, CCH1, CCH2, CCX1, CCX2, BDistance, Hoverlapping, MinHeight;
                double HRatio;
                Blob CC1, CC2;
                NewImage myBMP = CustomImage ?? myimage.Copy();
                bW = myBMP.Width; bH = myBMP.Height;
                int stride = 4 * bW;
                CCsLabelsArray = new int[bH, bW];
                bool[,] Temp = new bool[bH, bW];
                bool[,] PassArr = new bool[bH, bW];
                //NewImage myNewImage = new NewImage(HelperFunctions.ToBitmapSource(myBMP.Clone().Not()));
                myBlobs = BlobCounter.GetObjectsWithoutArray(HelperFunctions.ApplyInvert(myBMP.Copy()), out int[] temp_ccs, out var maxcc);
                for (int i = 0; i < bH; i++)
                    for (int j = 0; j < bW; j++)
                        CCsLabelsArray[i, j] = temp_ccs[i * bW + j];

                for (I = 0; I < bH; I++)
                    for (J = 0; J < bW; J++)
                        Temp[I, J] = (myBMP.Image[I * stride + 4 * J] == 0) ? true : false;


                for (I = 1; I < bH - 1; I++)
                {
                    for (J = 1; J < bW - 2; J++)
                    {
                        if (!PassArr[I, J])
                        {
                            if (CCsLabelsArray[I, J] > 0 && CCsLabelsArray[I, J + 1] <= 0)
                            {
                                PassArr[I, J + 1] = true;
                                id = CCsLabelsArray[I, J];
                                CC1 = myBlobs[id - 1];
                                CCH1 = CC1.height;
                                CCX1 = CC1.Right;
                                K = J + 1; Store = K;
                                do
                                {
                                    K++;
                                    PassArr[I, K] = true;
                                }
                                while (CCsLabelsArray[I, K] == 0 && K < bW - 1);
                                PassArr[I, K] = false;
                                if (CCsLabelsArray[I, K] == 0) continue;

                                if (CCsLabelsArray[I, K] == id)
                                {
                                    for (L = Store; L < K; L++)
                                        Temp[I, L] = true;
                                }
                                else
                                {
                                    id2 = CCsLabelsArray[I, K];
                                    CC2 = myBlobs[id2 - 1];
                                    CCH2 = CC2.height;
                                    CCX2 = CC2.X;
                                    HRatio = Math.Max(CCH1, CCH2) / (double)Math.Min(CCH1, CCH2);
                                    BDistance = CCX2 - CCX1;
                                    MinHeight = Math.Min(CCH1, CCH2);
                                    Hoverlapping = Math.Abs(Math.Max(CC1.Y, CC2.Y) - Math.Min(CC1.Bottom + 1, CC2.Bottom + 1));
                                    if (HRatio <= HeightRatio_th &&
                                        BDistance <= blockdistance_a * Math.Min(CCH1, CCH2) &&
                                        Hoverlapping >= overlapping_c * MinHeight)
                                    {
                                        for (L = Store; L < K; L++)
                                            if (CheckNeighborhood(I, L, id, id2, bW) == false)
                                            {
                                                Temp[I, L] = true;
                                            }
                                            else
                                            {
                                                for (M = Store; M <= L; M++)
                                                    Temp[I, M] = false;
                                            }
                                    }
                                }


                            }
                        }
                    }
                }
                for (I = 0; I < bH; I++)
                    for (J = 0; J < bW; J++)
                        if (Temp[I, J])
                        {
                            myBMP.Image[I * stride + 4 * J] = 0;
                            myBMP.Image[I * stride + 4 * J + 1] = 0;
                            myBMP.Image[I * stride + 4 * J + 2] = 0;
                        }

                return myBMP;
            }

            private bool CheckNeighborhood(int I, int L, int id, int id2, int bW)
            {
                bool Result = false;
                for (int R = I - 1; R <= I + 1; R++)
                    for (int C = L - 1; C <= L + 1; C++)
                        if (CCsLabelsArray[R, C] > 0 && CCsLabelsArray[R, C] != id && CCsLabelsArray[R, C] != id2)
                            Result = true;
                return Result;
            }


        }

        class BlobCounter
        {
            private int objectsCount;
            private int[] objectLabels;

            // Objects count property
            public int ObjectsCount
            {
                get { return objectsCount; }
            }
            // Obeject labels property
            public int[] ObjectLabels
            {
                get { return objectLabels; }
            }

            // ProcessImage is only builds object labels map and count objects
            public void ProcessImage(byte[] src1, int width, int height)
            {
                // get source image size

                // no-no-no, we don't want one pixel width images
                if (width == 1)
                    throw new ArgumentException("Too small image");

                // allocate labels array
                objectLabels = new int[width * height];
                // initial labels count
                int labelsCount = 0;

                // create map
                int maxObjects = ((width / 2) + 1) * ((height / 2) + 1) + 1;
                int[] map = new int[maxObjects];

                // initially map all labels to themself
                for (int i = 0; i < maxObjects; i++)
                {
                    map[i] = i;
                }
                int p = 0, src = 0;
                int srcStride = 4 * width;

                // 1 - for pixels of the first row
                if (src1[src] != 0)
                {
                    objectLabels[p] = ++labelsCount;
                }
                src += 4;
                ++p;

                for (int x = 1; x < width; x++, src += 4, p++)
                {
                    // check if we need to label current pixel
                    if (src1[src] != 0)
                    {
                        // check if the previous pixel already labeled
                        if (src1[src - 4] != 0)
                        {
                            // label current pixel, as the previous
                            objectLabels[p] = objectLabels[p - 1];
                        }
                        else
                        {
                            // create new label
                            objectLabels[p] = ++labelsCount;
                        }
                    }
                }

                // 2 - for other rows
                // for each row
                for (int y = 1; y < height; y++)
                {
                    // for the first pixel of the row, we need to check
                    // only upper and upper-right pixels
                    if (src1[src] != 0)
                    {
                        // check surrounding pixels
                        if (src1[src - srcStride] != 0)
                        {
                            // label current pixel, as the above
                            objectLabels[p] = objectLabels[p - width];
                        }
                        else if (src1[src + 4 - srcStride] != 0)
                        {
                            // label current pixel, as the above right
                            objectLabels[p] = objectLabels[p + 1 - width];
                        }
                        else
                        {
                            // create new label
                            objectLabels[p] = ++labelsCount;
                        }
                    }
                    src += 4;
                    ++p;

                    // check left pixel and three upper pixels
                    for (int x = 1; x < width - 1; x++, src += 4, p++)
                    {
                        if (src1[src] != 0)
                        {
                            // check surrounding pixels
                            if (src1[src - 4] != 0)
                            {
                                // label current pixel, as the left
                                objectLabels[p] = objectLabels[p - 1];
                            }
                            else if (src1[src - 4 - srcStride] != 0)
                            {
                                // label current pixel, as the above left
                                objectLabels[p] = objectLabels[p - 1 - width];
                            }
                            else if (src1[src - srcStride] != 0)
                            {
                                // label current pixel, as the above
                                objectLabels[p] = objectLabels[p - width];
                            }

                            if (src1[src + 4 - srcStride] != 0)
                            {
                                if (objectLabels[p] == 0)
                                {
                                    // label current pixel, as the above right
                                    objectLabels[p] = objectLabels[p + 1 - width];
                                }
                                else
                                {
                                    int l1 = objectLabels[p];
                                    int l2 = objectLabels[p + 1 - width];

                                    if ((l1 != l2) && (map[l1] != map[l2]))
                                    {
                                        // merge
                                        if (map[l1] == l1)
                                        {
                                            // map left value to the right
                                            map[l1] = map[l2];
                                        }
                                        else if (map[l2] == l2)
                                        {
                                            // map right value to the left
                                            map[l2] = map[l1];
                                        }
                                        else
                                        {
                                            // both values already mapped
                                            map[map[l1]] = map[l2];
                                            map[l1] = map[l2];
                                        }

                                        // reindex
                                        for (int i = 1; i <= labelsCount; i++)
                                        {
                                            if (map[i] != i)
                                            {
                                                // reindex
                                                int j = map[i];
                                                while (j != map[j])
                                                {
                                                    j = map[j];
                                                }
                                                map[i] = j;
                                            }
                                        }
                                    }
                                }
                            }

                            if (objectLabels[p] == 0)
                            {
                                // create new label
                                objectLabels[p] = ++labelsCount;
                            }
                        }
                    }

                    // for the last pixel of the row, we need to check
                    // only upper and upper-left pixels
                    if (src1[src] != 0)
                    {
                        // check surrounding pixels
                        if (src1[src - 4] != 0)
                        {
                            // label current pixel, as the left
                            objectLabels[p] = objectLabels[p - 1];
                        }
                        else if (src1[src - 4 - srcStride] != 0)
                        {
                            // label current pixel, as the above left
                            objectLabels[p] = objectLabels[p - 1 - width];
                        }
                        else if (src1[src - srcStride] != 0)
                        {
                            // label current pixel, as the above
                            objectLabels[p] = objectLabels[p - width];
                        }
                        else
                        {
                            // create new label
                            objectLabels[p] = ++labelsCount;
                        }
                    }
                    src += 4;
                    ++p;

                }


                // allocate remapping array
                int[] reMap = new int[map.Length];

                // count objects and prepare remapping array
                objectsCount = 0;
                for (int i = 1; i <= labelsCount; i++)
                {
                    if (map[i] == i)
                    {
                        // increase objects count
                        reMap[i] = ++objectsCount;
                    }
                }
                // second pass to compete remapping
                for (int i = 1; i <= labelsCount; i++)
                {
                    if (map[i] != i)
                    {
                        reMap[i] = reMap[map[i]];
                    }
                }

                // repair object labels
                for (int i = 0, n = objectLabels.Length; i < n; i++)
                {
                    objectLabels[i] = reMap[objectLabels[i]];
                }
            }

            // Get array of objects rectangles
            public static Rectangle[] GetObjectRectangles(byte[] src, int width, int height)
            {
                BlobCounter blobCounter = new BlobCounter();

                // process the image
                blobCounter.ProcessImage(src, width, height);

                int[] labels = blobCounter.ObjectLabels;
                int count = blobCounter.ObjectsCount;

                int i = 0, label;

                // create object coordinates arrays
                int[] x1 = new int[count + 1];
                int[] y1 = new int[count + 1];
                int[] x2 = new int[count + 1];
                int[] y2 = new int[count + 1];

                for (int j = 1; j <= count; j++)
                {
                    x1[j] = width;
                    y1[j] = height;
                }

                // walk through labels array
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++, i++)
                    {
                        // get current label
                        label = labels[i];

                        // skip unlabeled pixels
                        if (label == 0)
                            continue;

                        // check and update all coordinates

                        if (x < x1[label])
                        {
                            x1[label] = x;
                        }
                        if (x > x2[label])
                        {
                            x2[label] = x;
                        }
                        if (y < y1[label])
                        {
                            y1[label] = y;
                        }
                        if (y > y2[label])
                        {
                            y2[label] = y;
                        }
                    }
                }

                // create rectangles
                var rects = new Rectangle[count];

                for (int j = 1; j <= count; j++)
                {
                    rects[j - 1] = new Rectangle(x1[j], y1[j], x2[j] - x1[j] + 1, y2[j] - y1[j] + 1);
                }

                return rects;
            }

            public static Blob[] GetObjectsWithoutArray(NewImage SourceImage) => GetObjectsWithoutArray(SourceImage, out int[] labels, out var objcounts);

            public static Blob[] GetObjectsWithoutArray(NewImage SourceImage, out int[] labels, out int ObjectsCount)
            {
                BlobCounter blobCounter = new BlobCounter();
                byte[] src = SourceImage.Image;
                int width = SourceImage.Width;
                int height = SourceImage.Height;
                // process the image
                blobCounter.ProcessImage(src, width, height);

                labels = blobCounter.ObjectLabels;
                int count = blobCounter.ObjectsCount;
                ObjectsCount = count;
                int i = 0, label;

                // --- STEP 1 - find each objects coordinates

                // create object coordinates arrays
                int[] x1 = new int[count + 1];
                int[] y1 = new int[count + 1];
                int[] x2 = new int[count + 1];
                int[] y2 = new int[count + 1];

                for (int k = 1; k <= count; k++)
                {
                    x1[k] = width;
                    y1[k] = height;
                }

                // walk through labels array
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++, i++)
                    {
                        // get current label
                        label = labels[i];

                        // skip unlabeled pixels
                        if (label == 0)
                            continue;

                        // check and update all coordinates

                        if (x < x1[label])
                        {
                            x1[label] = x;
                        }
                        if (x > x2[label])
                        {
                            x2[label] = x;
                        }
                        if (y < y1[label])
                        {
                            y1[label] = y;
                        }
                        if (y > y2[label])
                        {
                            y2[label] = y;
                        }
                    }
                }

                // --- STEP 2 - get each object
                Blob[] objects = new Blob[count];

                // create each array
                for (int k = 1; k <= count; k++)
                {
                    int xmin = x1[k];
                    int xmax = x2[k];
                    int ymin = y1[k];
                    int ymax = y2[k];
                    int objectWidth = xmax - xmin + 1;
                    int objectHeight = ymax - ymin + 1;

                    objects[k - 1] = new Blob(new System.Windows.Point(xmin, ymin), objectHeight, objectWidth);
                }

                return objects;
            }

            // Get array of objects images
            public static Blob[] GetObjectsWithArray(NewImage SourceImage)
            {
                byte[] src = SourceImage.Image;
                int width = SourceImage.Width;
                int height = SourceImage.Height;

                BlobCounter blobCounter = new BlobCounter();

                // process the image
                blobCounter.ProcessImage(src, width, height);

                int[] labels = blobCounter.ObjectLabels;
                int count = blobCounter.ObjectsCount;

                // image size
                int i = 0, label;

                // --- STEP 1 - find each objects coordinates

                // create object coordinates arrays
                int[] x1 = new int[count + 1];
                int[] y1 = new int[count + 1];
                int[] x2 = new int[count + 1];
                int[] y2 = new int[count + 1];

                for (int k = 1; k <= count; k++)
                {
                    x1[k] = width;
                    y1[k] = height;
                }

                // walk through labels array
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++, i++)
                    {
                        // get current label
                        label = labels[i];

                        // skip unlabeled pixels
                        if (label == 0)
                            continue;

                        // check and update all coordinates

                        if (x < x1[label])
                        {
                            x1[label] = x;
                        }
                        if (x > x2[label])
                        {
                            x2[label] = x;
                        }
                        if (y < y1[label])
                        {
                            y1[label] = y;
                        }
                        if (y > y2[label])
                        {
                            y2[label] = y;
                        }
                    }
                }

                // --- STEP 2 - get each object
                Blob[] objects = new Blob[count];




                int srcStride = 4 * width;

                // create each array
                for (int k = 1; k <= count; k++)
                {
                    int xmin = x1[k];
                    int xmax = x2[k];
                    int ymin = y1[k];
                    int ymax = y2[k];
                    int objectWidth = xmax - xmin + 1;
                    int objectHeight = ymax - ymin + 1;

                    bool[,] array = new bool[objectWidth, objectHeight];
                    int p = ymin * width + xmin;

                    int labelsOffset = width - objectWidth;

                    // for each line
                    for (int y = ymin; y <= ymax; y++)
                    {
                        // copy each pixel
                        for (int x = xmin; x <= xmax; x++, p++)
                        {
                            if (labels[p] == k)
                            {
                                array[x - xmin, y - ymin] = true;
                            }
                            else
                            {
                                array[x - xmin, y - ymin] = false;
                            }
                        }
                        p += labelsOffset;
                    }


                    objects[k - 1] = new Blob(array, new System.Windows.Point(xmin, ymin), objectHeight, objectWidth);
                }

                return objects;
            }



            // Get array of objects images
            public static Blob[] GetObjects(byte[] src, int width, int height)
            {
                BlobCounter blobCounter = new BlobCounter();

                // process the image
                blobCounter.ProcessImage(src, width, height);

                int[] labels = blobCounter.ObjectLabels;
                int count = blobCounter.ObjectsCount;

                // image size
                int i = 0, label;

                // --- STEP 1 - find each objects coordinates

                // create object coordinates arrays
                int[] x1 = new int[count + 1];
                int[] y1 = new int[count + 1];
                int[] x2 = new int[count + 1];
                int[] y2 = new int[count + 1];

                for (int k = 1; k <= count; k++)
                {
                    x1[k] = width;
                    y1[k] = height;
                }

                // walk through labels array
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++, i++)
                    {
                        // get current label
                        label = labels[i];

                        // skip unlabeled pixels
                        if (label == 0)
                            continue;

                        // check and update all coordinates

                        if (x < x1[label])
                        {
                            x1[label] = x;
                        }
                        if (x > x2[label])
                        {
                            x2[label] = x;
                        }
                        if (y < y1[label])
                        {
                            y1[label] = y;
                        }
                        if (y > y2[label])
                        {
                            y2[label] = y;
                        }
                    }
                }

                // --- STEP 2 - get each object
                Blob[] objects = new Blob[count];


                int srcStride = 4 * width;


                // create each image
                for (int k = 1; k <= count; k++)
                {
                    int xmin = x1[k];
                    int xmax = x2[k];
                    int ymin = y1[k];
                    int ymax = y2[k];
                    int objectWidth = xmax - xmin + 1;
                    int objectHeight = ymax - ymin + 1;
                    int dstStride = 4 * objectWidth;
                    byte[] dst = new byte[dstStride * objectHeight];

                    int p = ymin * width + xmin;

                    int labelsOffset = width - objectWidth;

                    // for each line
                    for (int y = ymin; y <= ymax; y++)
                    {
                        // copy each pixel
                        for (int x = xmin; x <= xmax; x++, p++)
                        {
                            if (labels[p] == k)
                            {
                                dst[4 * x + y * dstStride] = src[4 * (x + xmin) + (ymin + y) * srcStride];
                                dst[4 * x + y * dstStride + 1] = src[4 * (x + xmin) + (ymin + y) * srcStride + 1];
                                dst[4 * x + y * dstStride + 2] = src[4 * (x + xmin) + (ymin + y) * srcStride + 2];
                            }
                        }
                        p += labelsOffset;
                    }
                    // unlock destination image

                    objects[k - 1] = new Blob(dst, new System.Windows.Point(xmin, ymin), src, objectHeight, objectWidth);
                }


                return objects;
            }
        }
        class Lines
        {

            private static LineSegment2D[][] Detect(Image<Bgra, Byte> myimg, int Threshold, int MinLineWidth)
            {
                LineSegment2D[][] mylines = myimg.Convert<Gray, Byte>().Not().HoughLinesBinary(1, Math.PI / 180, Threshold, MinLineWidth, 0);
                return mylines;
            }

            public static Image<Bgra, Byte> RemoveLines(Image<Bgra, Byte> Image, int Threshold, int MinLineWidth, List<Blob> Blobs)
            {
                MinLineWidth = Convert.ToInt32(Blobs.Average(x => x.width)) / 4;
                foreach (var b in Blobs)
                {
                    Image.ROI = new System.Drawing.Rectangle(b.X, b.Y, b.width, b.height);
                    var myLines = Detect(Image, Threshold, MinLineWidth);
                    DrawLineSegments(myLines, ref Image);
                }
                Image.ROI = System.Drawing.Rectangle.Empty;
                return Image;
            }

            private static void Fill(System.Drawing.Point P1, System.Drawing.Point P2, ref Image<Bgra, byte> Image, bool HasChange)
            {
                double slope, yintersect;
                int x, y;
                bool start = false;
                int width = P1.X - P2.X + 1;
                if (width < 2) return;
                int number = 0;
                int number2 = 0;
                int newx, newy;
                int xminus, xplus;
                slope = ((P1.X - P2.X) == 0) ? 0 : (P1.Y - P2.Y) / ((double)P1.X - P2.X);
                yintersect = -slope * P1.X + P1.Y;
                start = false; number = 0; number2 = 0;

                int AccessX, AccessY;

                for (y = P1.Y; y <= P2.Y; y++)
                {
                    //y = (int)Math.Round(slope * x + yintersect);
                    x = (slope == 0) ? P1.X : (int)Math.Round((y - yintersect) / slope);
                    xplus = x + 1;
                    if (xplus >= width) xplus = width - 1;
                    if (HasChange)
                    {
                        AccessX = Image.ROI.Left + y;
                        AccessY = Image.ROI.Top + xplus;
                    }
                    else
                    {
                        AccessX = Image.ROI.Left + xplus;
                        AccessY = Image.ROI.Top + y;
                    }

                    if (Image.Data[AccessY, AccessX, 0] == 0)
                    {
                        number++;
                        if (start == false) start = true;
                        xminus = x - 1;
                        if (xminus < 0) xminus = 0;
                        if (HasChange)
                        {
                            AccessX = Image.ROI.Left + y;
                            AccessY = Image.ROI.Top + xminus;
                        }
                        else
                        {
                            AccessX = Image.ROI.Left + xminus;
                            AccessY = Image.ROI.Top + y;
                        }


                        if (Image.Data[AccessY, AccessX, 0] == 0)
                            number2++;
                    }
                    else
                    {
                        if (start)
                        {
                            if (Math.Abs(number2 - number) <= 100)
                            {
                                newy = y - Math.Max(number2, number);
                                newx = (slope == 0) ? P1.X : (int)Math.Round((newy - yintersect) / slope);
                                /*for (int j = 1; j <= Math.Max(number2, number); j++)
                                {
                                    newy = y - j;
                                    newx = (slope == 0) ? P1.X : (int)Math.Round((newy - yintersect) / slope);
                                    if (HasChange)
                                    {
                                        AccessX = Image.ROI.Left + newy;
                                        AccessY =Image.ROI.Top + newx;
                                    }
                                    else
                                    {
                                        AccessX = Image.ROI.Left + newx;
                                        AccessY = Image.ROI.Top + newy;
                                    }
                                    Image.Data[AccessY, AccessX, 0] = 0;
                                    Image.Data[AccessY, AccessX, 1] = 0;
                                    Image.Data[AccessY, AccessX, 2] = 0;
                                }*/
                                if (HasChange)
                                {
                                    Image.Draw(new LineSegment2D(
                                       new System.Drawing.Point(newy, newx), new System.Drawing.Point(y, x)),
                                       new Bgra(0, 0, 0, 0), 1);
                                }
                                else
                                {

                                    Image.Draw(new LineSegment2D(
                                        new System.Drawing.Point(newx, newy), new System.Drawing.Point(x, y)),
                                        new Bgra(0, 0, 0, 0), 1);
                                }
                            }
                            number = 0; number2 = 0;
                            start = false;
                        }
                    }
                }
            }

            private static void DrawLineSegments(LineSegment2D[][] lines, ref Image<Bgra, byte> Image)
            {

                for (int i = 0; i < lines.Count(); i++)
                {
                    //myimg.Draw(lines[i][0], new Bgra(255, 0, 0, 255), 1);

                    foreach (var l in lines[i])
                    {
                        Image.Draw(l, new Bgra(255, 255, 255, 255), 1);
                        /* if (Math.Abs(l.P1.X - l.P2.X) < Math.Abs(l.P1.Y - l.P2.Y))
                         {
                             fill(l.P1, l.P2, ref Image, false);
                         }
                         else
                         {
                             fill(
                                 new System.Drawing.Point(l.P1.Y, l.P1.X),
                                 new System.Drawing.Point(l.P2.Y, l.P2.X),
                                 ref Image, true);
                         }
                         */
                    }
                }
            }



        }

        class Filtering
        {
            private List<Blob> RejBlobs;
            //private List<Blob> PassBlobs;
            //private List<Blob> BlobsWithoutPan;
            private List<Blob> FirstPassBlobs;
            private List<Blob> InitBlobs;
            private MyARLSA ARLSA;
            public int FilteringWidth = 5;
            public int FilteringHeight = 5;

            public Filtering(MyARLSA arlsa, int FilteringWidth, int FilteringHeight)
            {
                this.RejBlobs = new List<Blob>();
                //this.PassBlobs = new List<Blob>();
                this.FirstPassBlobs = new List<Blob>();
                //this.BlobsWithoutPan = new List<Blob>();
                this.ARLSA = arlsa;
                this.FilteringWidth = FilteringWidth;
                this.FilteringHeight = FilteringHeight;
            }

            public NewImage FilterOut(NewImage initmyImage, bool PunctuationMarks = false)
            {
                this.RejBlobs.Clear();
                //this.PassBlobs.Clear();
                this.FirstPassBlobs.Clear();
                //this.BlobsWithoutPan.Clear();
                NewImage myImage = initmyImage;
                InitBlobs = BlobCounter.GetObjectsWithArray(HelperFunctions.ApplyInvert(initmyImage.Copy())).ToList();
                InitFilter();
                Filter();
                Remove(ref myImage, RejBlobs);
                //if (EnableDebug)
                //{
                //    HelperFunctions.SaveImage("InitFiltering.bmp", myImage);
                //    HelperFunctions.DrawResultsBlobs(BlobCounter.GetObjectsWithArray(HelperFunctions.ApplyInvert(myImage.Copy())).ToList(), HelperFunctions.ToIImage(myImage.Copy())).Save("InitFilteringCC.png");
                //}
                //PassBlobs.Clear();
                FirstPassBlobs.Clear();
                RejBlobs.Clear();
                /*RemovePanctuation(ref myImage);
                Remove(ref myImage, RejBlobs);
                if (EnableDebug)
                    HelperFunctions.SaveImage("RemovePanctuationMarks.bmp", myImage);*/
                GC.Collect();
                GC.WaitForPendingFinalizers();
                return myImage;
            }

            private void RemovePanctuation(ref NewImage myImage)
            {
                //ARLSA myarlsa = new ARLSA();
                double previos_a = ARLSA.ARLSA_a;
                ARLSA.ARLSA_a = 1.5;
                NewImage imgi2 = ARLSA.PLAImage(myImage.Copy());
                //myarlsa = null;
                ARLSA.ARLSA_a = previos_a;
                //HelperFunctions.SaveImage("i2.bmp", imgi2);
                //HelperFunctions.SaveImage("i1.bmp", myImage);
                var blobs = BlobCounter.GetObjectsWithoutArray(HelperFunctions.ApplyInvert(imgi2.Copy()));
                int stride = 4 * imgi2.Width;
                int p1, p2;
                foreach (var b in blobs)
                {
                    p1 = 0; p2 = 0;
                    for (int y = 0; y < b.height; y++)
                    {
                        for (int x = 0; x < b.width; x++)
                        {
                            if (myImage.Image[4 * (b.X + x) + (b.Y + y) * stride] == 0)
                            {
                                p1++;
                            }
                            if (imgi2.Image[4 * (b.X + x) + (b.Y + y) * stride] == 0)
                            {
                                p2++;
                            }
                        }
                    }
                    if ((p2 / (double)p1).CompareTo(ARLSA.Pr) <= 0)
                        RejBlobs.Add(b);
                    //else
                    //BlobsWithoutPan.Add(b);
                }
            }


            public void Filter()
            {
                //int AHE = this.AHE(AHE_Number);
                int AHE = (int)Math.Round(FirstPassBlobs.Average(x => x.height));
                CalcDensityAndElong();
                foreach (var b in FirstPassBlobs)
                {
                    if (//b.height <= (double)AHE / 4 ||
                        b.Density <= 0.05 || b.Density >= 0.9 ||
                        b.Elongation <= 0.08)
                        RejBlobs.Add(b);
                }
            }

            private void InitFilter()
            {
                foreach (var b in InitBlobs)
                {
                    if (b.width > FilteringWidth && b.height > FilteringHeight)
                        FirstPassBlobs.Add(b);
                    else
                        RejBlobs.Add(b);
                }
            }
            public void FinalFiltering(List<Blob> InputBlobs, out List<Blob> PassBlobs, out List<Blob> RejBlobs)
            {
                PassBlobs = new List<Blob>(); RejBlobs = new List<Blob>();
                foreach (var b in InputBlobs)
                {
                    if (b.width <= FilteringWidth || b.height <= FilteringHeight)
                        RejBlobs.Add(b);
                    else
                        PassBlobs.Add(b);
                }
            }

            private void Remove(ref NewImage myimage, List<Blob> RemBlobs)
            {
                int stride = myimage.Width * 4;
                foreach (Blob b in RemBlobs)
                {
                    for (int yy = 0; yy < b.height; yy++)
                        for (int xx = 0; xx < b.width; xx++)
                            //if (myimage.Image[4 * (b.X + xx) + (b.Y + yy) * stride] == 0)
                            if (b.BlobArray[xx, yy])
                            {
                                myimage.Image[4 * (b.X + xx) + (b.Y + yy) * stride] = 255;
                                myimage.Image[4 * (b.X + xx) + 1 + (b.Y + yy) * stride] = 255;
                                myimage.Image[4 * (b.X + xx) + 2 + (b.Y + yy) * stride] = 255;
                                myimage.Image[4 * (b.X + xx) + 3 + (b.Y + yy) * stride] = 255;
                            }
                }
            }

            public void CalcDensityAndElong()
            {
                int blacks = 0;
                foreach (var b in FirstPassBlobs)
                {
                    blacks = 0;
                    for (int y = 0; y < b.height; y++)
                        for (int x = 0; x < b.width; x++)
                            if (b.BlobArray[x, y]) blacks++;
                    //if (myimage.Image[4 * (b.X + x) + (b.Y + y) * stride] == 0) blacks++;
                    b.Density = blacks / (double)(b.width * b.height);
                    b.Elongation = Math.Min(b.width, b.height) / (double)Math.Max(b.width, b.height);
                }

            }

            public int AHE(int Numbers)
            {
                int Max = FirstPassBlobs.Max(x => x.height);
                int leng = FirstPassBlobs.Count() - 1;
                int[] histogram = new int[Max + 1];
                //Dictionary<int, bool> Previous = new Dictionary<int, bool>();
                Random rnd = new Random();
                int temp;
                for (int i = 0; i < Numbers; i++)
                {
                    temp = rnd.Next(leng);
                    //if (!Previous.ContainsKey(temp))
                    //{
                    // Previous.Add(temp, true);
                    histogram[FirstPassBlobs[temp].height]++;
                    //}

                }
                int maxv = histogram.Max();
                return histogram.Select((x, index) => index).Where(x => histogram[x] == maxv).Single();
            }
        }
    }


}
