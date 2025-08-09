using Emgu.CV;
using Emgu.CV.Structure;
using MoreLinq.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transpro.Models;

namespace Transpro.Segmentation
{
    internal static class XYCut
    {

        internal static event EventHandler<XYCutStagedState> XYCutStagedChanged;
        internal static event EventHandler<int> XYCutValueChanged;
        internal static XYCutStagedState CurrentState;

        internal static IEnumerable<Rectangle> GetStagedRegion(Image<Gray, byte> currentBinarizationImage, int filteringWidth, int filteringHeight)
        {
            using var grayBin = currentBinarizationImage.Not();
            var cleanImg = ImageFunctions.CleanUp(grayBin, filteringWidth, filteringHeight);
            Rectangle region = GetRegion(cleanImg, 2 * filteringWidth, 2 * filteringHeight);
            CurrentState = new XYCutStagedState
            {
                CurrentImage = cleanImg,
                Region = region,
                CurrentStage = XYCutStagedState.XYCutStage.Region
            };
            XYCutStagedChanged(null, CurrentState);
            return Array.Empty<Rectangle>();
        }

        internal static void GetStagedRows(int linesNumber)
        {
            CurrentState.CurrentStage = XYCutStagedState.XYCutStage.Line;
            CurrentState.Rows = GetRows(CurrentState.CurrentImage, CurrentState.Region, linesNumber)
                .Select((row, index) => (row, index)).ToDictionary(k => k.index, v => v.row);
            XYCutStagedChanged(null, CurrentState);
        }

        internal static void GetStagedValleys((int Length, int CharacterIndex)[][] CharactersNumber)
        {
            CurrentState.CurrentStage = XYCutStagedState.XYCutStage.Valley;
            CurrentState.Valleys = CurrentState.Rows.SelectMany((row) =>
           {
               return GetCorrectValleysInfo(GetZeroValleys(
                   CurrentState.CurrentImage, CharactersNumber[row.Key], row.Value), row.Key);
           }).Select((valley, index) => (valley, index)).ToDictionary(k => k.index, v => v.valley); ;
            XYCutStagedChanged(null, CurrentState);
        }

        internal static void GetStagedWords()
        {
            CurrentState.CurrentStage = XYCutStagedState.XYCutStage.Word;
            var words = new List<WordInfo>();
            var id = 0;
            foreach (var valleys in CurrentState.Valleys.GroupBy(v => v.Value.Row).OrderBy(x => x.Key))
            {
                var selectedValleys = valleys.Select(x => x.Value).Where(x => x.IsCorrect).Select(x => x.Position).OrderBy(x => x).ToArray();
                var row = CurrentState.Rows[valleys.Key];

                if (!selectedValleys.Any())
                {
                    words.Add(new WordInfo
                    {
                        Id = id,
                        LineId = valleys.Key,
                        Rect = row
                    });
                    continue;
                }

                words.Add(new WordInfo
                {
                    Id = id,
                    LineId = valleys.Key,
                    Rect = ImageFunctions.SmartResize(CurrentState.CurrentImage, new Rectangle(
                    row.X, row.Y,
                    selectedValleys[0], row.Height
                    ))
                });

                for (int v = 1; v < selectedValleys.Length; v++)
                {
                    words.Add(new WordInfo
                    {
                        Id = id,
                        LineId = valleys.Key,
                        Rect = ImageFunctions.SmartResize(CurrentState.CurrentImage, new Rectangle(
                    row.X + selectedValleys[v - 1], row.Y,
                    selectedValleys[v] - selectedValleys[v - 1], row.Height
                    ))
                    });
                }
                words.Add(new WordInfo
                {
                    Id = id,
                    LineId = valleys.Key,
                    Rect = ImageFunctions.SmartResize(CurrentState.CurrentImage, new Rectangle(
                   row.X + selectedValleys[selectedValleys.Length - 1], row.Y,
                   row.Width - selectedValleys[selectedValleys.Length - 1], row.Height
                   ))
                });
                id++;
            }
            CurrentState.Words = words;
            XYCutStagedChanged(null, CurrentState);
        }

        public static Rectangle GetRectFromValley(XYCutStagedState.ValleyInfo Valley)
        {
            CurrentState.Rows.TryGetValue(Valley.Row, out Rectangle row);
            return new Rectangle(row.X + Valley.Position, row.Y, 4, row.Height);
        }

        public static void SetStaggedNewRect(int id, Rectangle Rect, RectangleAction Action)
        {

            switch (CurrentState.CurrentStage)
            {
                case XYCutStagedState.XYCutStage.Region:
                    if (MainWindow.CurrentState.GuidedResize && Action == RectangleAction.Resize)
                        Rect = ImageFunctions.SmartResize(MainWindow.CurrentState.CurrentBinarizationImage, Rect);
                    CurrentState.Region = Rect;
                    break;
                case XYCutStagedState.XYCutStage.Line:
                    if (MainWindow.CurrentState.GuidedResize && Action == RectangleAction.Resize)
                        Rect = ImageFunctions.SmartResize(MainWindow.CurrentState.CurrentBinarizationImage, Rect);
                    if (CurrentState.Rows.ContainsKey(id))
                        CurrentState.Rows[id] = Rect;
                    break;
                case XYCutStagedState.XYCutStage.Valley:
                    if (CurrentState.Valleys.ContainsKey(id))
                    {
                        var valley = CurrentState.Valleys[id];
                        var row = CurrentState.Rows[valley.Row];
                        valley.Position = Rect.X - row.X;
                    }
                    break;
                case XYCutStagedState.XYCutStage.Word:
                default:
                    break;
            }
            XYCutValueChanged?.Invoke(null, id);
        }

        static IEnumerable<XYCutStagedState.ValleyInfo> GetAllValleysInfo((int[] bestZeros, int[] allzeros) zeroValleys, int rowIndex)
        {
            (int[] bestZeros, int[] allzeros) = zeroValleys;
            var bestZeroHashset = new HashSet<int>();
            foreach (var b in bestZeros)
                bestZeroHashset.Add(b);

            return allzeros.Select(x => new XYCutStagedState.ValleyInfo
            {
                Row = rowIndex,
                IsCorrect = bestZeroHashset.Contains(x),
                Position = x
            });
        }

        static IEnumerable<XYCutStagedState.ValleyInfo> GetCorrectValleysInfo((int[] bestZeros, int[] allzeros) zeroValleys, int rowIndex)
        {

            return zeroValleys.bestZeros.Select(x => new XYCutStagedState.ValleyInfo
            {
                Row = rowIndex,
                IsCorrect = true,
                Position = x
            });
        }



        public static IEnumerable<WordInfo> GetSegments(Image<Gray, byte> binImage, int linesNumber, (int Length, int CharacterIndex)[][] CharactersNumber, int minWidth = 5, int minHeight = 5)
        {
            using var grayBin = binImage.Not();
            var cleanImg = ImageFunctions.CleanUp(grayBin, minWidth, minHeight);
            Rectangle region = GetRegion(cleanImg, 2 * minWidth, 2 * minHeight);
            Rectangle[] rows = GetRows(cleanImg, region, linesNumber);
            var words = new List<WordInfo>[rows.Count()];
            int id = 0;
            for (int r = 0; r < rows.Count(); r++)
            {
                words[r] = new List<WordInfo>();
                (int[] valleys, _) = GetZeroValleys(cleanImg, CharactersNumber[r], rows[r]);



                if (!valleys.Any())
                {
                    words[r].Add(new WordInfo
                    {
                        Id = id,
                        LineId = r,
                        Rect = rows[r]
                    });
                    continue;
                }

                words[r].Add(new WordInfo
                {
                    Id = id,
                    LineId = r,
                    Rect = ImageFunctions.SmartResize(cleanImg, new Rectangle(
                    rows[r].X, rows[r].Y,
                    valleys[0], rows[r].Height
                    ))
                });

                for (int v = 1; v < valleys.Length; v++)
                {
                    words[r].Add(new WordInfo
                    {
                        Id = id,
                        LineId = r,
                        Rect = ImageFunctions.SmartResize(cleanImg, new Rectangle(
                    rows[r].X + valleys[v - 1], rows[r].Y,
                    valleys[v] - valleys[v - 1], rows[r].Height
                    ))
                    });
                }
                words[r].Add(new WordInfo
                {
                    Id = id,
                    LineId = r,
                    Rect = ImageFunctions.SmartResize(cleanImg, new Rectangle(
                   rows[r].X + valleys[valleys.Length - 1], rows[r].Y,
                   rows[r].Width - valleys[valleys.Length - 1], rows[r].Height
                   ))
                });
                id++;
            }
            cleanImg.Dispose();
            return words.SelectMany(x => x);
        }



        static (int[] bestZeros, int[] zero) GetZeroValleys(Image<Gray, byte> cleanImg, (int Length, int CharacterIndex)[] CharactersNumber, Rectangle Row)
        {
            var histogramX = GetHistogramX(cleanImg, Row);
            Debug.SaveProjection(histogramX, "row");
            var histogramXSpan = new Span<int>(histogramX);
            int[] zeroHistogram = CountZeros(histogramX);
            Dictionary<int, int> distanceZeros = DistanceZeros(zeroHistogram);
            int totalNumberCharacters = CharactersNumber.Where(x => x.Length > 0).Sum(x => x.Length);
            float characterWidthPixel = Row.Width / (float)totalNumberCharacters;

            float[] wordsLength = CharactersNumber.Where(x => x.Length > 0).Select(x => characterWidthPixel * x.Length).ToArray();
            return FindBestZeros(zeroHistogram, wordsLength);
        }

        static Rectangle[] GetRows(Image<Gray, byte> cleanImg, Rectangle region, int linesNumber)
        {
            var histogramY = new int[region.Height];
            for (int y = region.Y; y < region.Bottom; y++)
            {
                int numberBins = 0;
                for (int x = region.X; x < region.Right; x++)
                {
                    if (cleanImg.Data[y, x, 0] == 0)
                        numberBins++;
                }
                histogramY[y - region.Y] = numberBins;
            }
            var intervalY = region.Height / (linesNumber);
            Debug.SaveProjection(histogramY, "projectionY");
            var histogramYSpan = new ReadOnlySpan<int>(histogramY);

            var rows = GetRowsBetweenValleys(histogramYSpan, intervalY, region.Size)
                .Select(r => new Rectangle(r.X + region.X, r.Y + region.Y, r.Width, r.Height))
                .Select(r => ImageFunctions.SmartResize(cleanImg, r))
                .ToArray();
            //cleanImg._Not();
            //ImageFunctions.CleanUp(ref cleanImg, minWidth, minHeight, rows);
            //cleanImg._Not();
            //return rows.Select(r => ImageFunctions.SmartResize(cleanImg, r)).ToArray();
            return rows;
        }

        static Rectangle GetRegion(Image<Gray, byte> cleanImg, int minWidth, int minHeight)
        {
            var region = new Rectangle(0, 0, cleanImg.Width, cleanImg.Height);
            //using var regionCleanImg = ImageFunctions.CleanUp(cleanImg.Clone(), minWidth, minHeight);
            //regionCleanImg._Not();
            cleanImg._Not();
            return ImageFunctions.SmartResize(cleanImg, region);
        }

        static (int[] best, int[] all) FindBestZeros(int[] zeroHistogram, float[] wordsLength)
        {
            if (wordsLength.Length <= 1)
                return (Array.Empty<int>(), Array.Empty<int>());
            int maxZeroValue = zeroHistogram.Max();
            var zerosLocationIndex = zeroHistogram
                .Select((value, index) => (value, index))
                .Where(x => x.value > 1)
                .OrderByDescending(x => x.value)
                .Take((int)(1.5 * wordsLength.Length))
                .Select(x => x.index).ToArray();
            if (zerosLocationIndex.Length < wordsLength.Length)
                return (zerosLocationIndex, zerosLocationIndex);

            var combinations = Combinations.CombinationsOfK(zerosLocationIndex, wordsLength.Length - 1).ToArray();
            var costs = combinations.AsParallel()
                .Select((c, index) => (
                                        index,
                                        cost: GetCost(c.OrderBy(x => x).ToArray(), zeroHistogram, wordsLength, maxZeroValue)))
                .OrderBy(x => x.cost);
            var bestCost = costs.First();
            return (combinations[bestCost.index].ToArray(), zerosLocationIndex);
        }
        static float GetCost(int[] zeroLocationsIndex, int[] zeroHistogram, float[] wordLength, int maxZeroValue)
        {

            float cost = Cost(
                maxZeroValue,
                zeroHistogram[zeroLocationsIndex[0]],
                zeroLocationsIndex[0],
                wordLength[0]);
            for (int i = 1; i < zeroLocationsIndex.Length; i++)
            {
                cost += Cost(
                    maxZeroValue,
                    zeroHistogram[zeroLocationsIndex[i]],
                    zeroLocationsIndex[i] - zeroLocationsIndex[i - 1],
                         wordLength[i]
                    );
            }
            cost += Cost(maxZeroValue, maxZeroValue,
                zeroHistogram.Length - zeroLocationsIndex[zeroLocationsIndex.Length - 1],
                wordLength[wordLength.Length - 1]
                );
            return cost;
        }

        static List<Rectangle> GetRowsBetweenValleys(ReadOnlySpan<int> histogram, int interval, Size Image)
        {
            var valleys = GetValleys(histogram, interval);


            int previousValleys = valleys[0].index;
            var rects = new List<Rectangle>();
            for (int p = 1; p < valleys.Count(); p++)
            {
                rects.Add(new Rectangle(0, previousValleys, Image.Width, valleys[p].index - previousValleys));
                previousValleys = valleys[p].index;
                if (p == valleys.Length - 1)
                    rects.Add(new Rectangle(0, previousValleys, Image.Width, Image.Height - previousValleys));
            }

            return rects;
        }

        static float Cost(int MaxValue, int Value, int ImageLength, float TextLength) =>
            (1 - (Value / MaxValue)) * Math.Abs(ImageLength - TextLength);



        static Dictionary<int, int> DistanceZeros(int[] ZeroHistogram)
        {
            var distanceZeros = new Dictionary<int, int>();
            int distance = 0;
            for (int i = 0; i < ZeroHistogram.Length; i++)
            {
                if (ZeroHistogram[i] == 0)
                {
                    distance++;
                }
                else
                {
                    distanceZeros.Add(i, distance);
                    distance = 0;
                }
            }
            return distanceZeros;
        }

        static int[] GetHistogramX(Image<Gray, byte> Img, Rectangle Row)
        {
            var histogramX = new int[Row.Width];
            for (int y = Row.Y; y < Row.Bottom; y++)
            {
                for (int x = Row.X; x < Row.Right; x++)
                {
                    if (Img.Data[y, x, 0] == 0)
                        histogramX[x - Row.X]++;
                }
            }
            return histogramX;

        }

        static int[] CountZeros(int[] Histogram)
        {
            var zeroHistogram = new int[Histogram.Length];
            for (int i = 1; i < Histogram.Length; i++)
            {
                if (Histogram[i] != 0)
                {
                    zeroHistogram[i] = 0;
                    continue;
                }
                zeroHistogram[i] = zeroHistogram[i - 1] + 1;

            }
            for (int i = Histogram.Length - 1; i >= 0; i--)
            {
                if (zeroHistogram[i] == 0) continue;
                var v = zeroHistogram[i];
                int halfV = (int)Math.Floor(v / 2.0);
                for (int j = 0; j < v; j++)
                {
                    zeroHistogram[i - j] = 0;
                }
                zeroHistogram[i - halfV] = v;
                i -= v;
            }
            return zeroHistogram;
        }



        static (float diff, float value) GetNormalize(Span<(int index, int value)> peaks, int maxValue)
        {
            float diff = 0;
            float value = 0;
            for (int i = 0; i < peaks.Length; i++)
            {
                value += Math.Abs(maxValue - peaks[i].value);
                if (i == 0) continue;
                diff += Math.Abs(peaks[i].index - peaks[i - 1].index);
            }
            return (diff / (peaks.Length - 1), value / peaks.Length);
        }

        static float CalculateCost(Span<(int index, int value)> peaks, int maxValue, float normalizeDiff, float normalizeValue)
        {
            float diffs = 0;
            float values = 0;
            for (int i = 0; i < peaks.Length; i++)
            {
                values += Math.Abs(maxValue - peaks[i].value);
                if (i == 0) continue;
                diffs += Math.Abs(peaks[i].index - peaks[i - 1].index);
            }
            values /= peaks.Length;
            values /= normalizeValue;
            diffs /= peaks.Length - 1;
            diffs /= normalizeDiff;
            return values + diffs;
        }






        static (int index, int value)[] GetValleys(ReadOnlySpan<int> histogram, int interval)
        {
            var peaks = new List<int>();
            for (int i = 0; i < histogram.Length; i += interval)
            {

                var array = histogram.Slice(i,
                    i + interval >= histogram.Length ? histogram.Length - i - 1 : interval
                    );
                if (array.Length == 0) continue;
                (int index, _) = LocalMaxima(array);
                peaks.Add(i + index);
            }

            return GetValleys(histogram, peaks);
        }

        static (int index, int value)[] GetValleysDirect(ReadOnlySpan<int> histogram, int interval)
        {
            var valleys = new List<(int index, int value)>();
            for (int i = 0; i < histogram.Length; i += interval)
            {

                var array = histogram.Slice(i,
                    i + interval >= histogram.Length ? histogram.Length - i - 1 : interval
                    );
                if (array.Length == 0) continue;
                (int index, int value) = LocalMinima(array);
                valleys.Add((i + index, value));
            }
            return valleys.ToArray();

        }



        static (int index, int value)[] GetValleys(ReadOnlySpan<int> histogram, List<int> peaks)
        {
            int previousPeaks = 0;
            var valleys = new List<(int index, int value)>();
            for (int i = 0; i < peaks.Count() - 1; i++)
            {

                var array = histogram.Slice(previousPeaks, peaks[i] - previousPeaks
                   );
                var (index, value) = LocalMinima(array);
                valleys.Add((previousPeaks + index, value));
                previousPeaks = peaks[i];
            }
            return valleys.ToArray();
        }




        static (int Index, int Value) LocalMinima(ReadOnlySpan<int> array)
        {
            int min = array[0];
            int minIndex = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                {
                    minIndex = i;
                    min = array[i];
                }
            }
            return (minIndex, min);
        }



        static (int Index, int Value) LocalMaxima(ReadOnlySpan<int> array)
        {
            int max = array[0];
            int maxIndex = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] >= max)
                {
                    maxIndex = i;
                    max = array[i];
                }
            }
            return (maxIndex, max);
        }


        #region NotUsed
        static List<(int Index, int Value)> LocalMinimaList(ReadOnlySpan<int> array)
        {
            int min = array[0];
            int minIndex = 0;
            var localMinima = new List<(int Index, int Value)>
            {
                (minIndex, min)
            };
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                {
                    localMinima.Clear();
                    minIndex = i;
                    min = array[i];
                    localMinima.Add((minIndex, min));
                }
                else if (array[i] == min)
                {
                    localMinima.Add((i, array[i]));
                }
            }
            return localMinima;
        }
        public static List<int> PeakinessTest(int[] histogram, double peakinessThres)
        {
            int j = 0;
            List<int> valleys = new List<int>();

            //The start of the valley
            int vA = histogram[j];
            int P = vA;

            //The end of the valley
            int vB = 0;

            //The width of the valley, default width is 1
            int W = 1;

            //The sum of the pixels between vA and vB
            int N = 0;

            //The measure of the peaks peakiness
            double peakiness = 0.0;

            int peak = 0;
            bool l = false;

            try
            {
                while (j < 254)
                {

                    l = false;
                    vA = histogram[j];
                    P = vA;
                    W = 1;
                    N = vA;

                    int i = j + 1;

                    //To find the peak
                    while (P < histogram[i])
                    {
                        P = histogram[i];
                        W++;
                        N += histogram[i];
                        i++;
                    }


                    //To find the border of the valley other side
                    peak = i - 1;
                    vB = histogram[i];
                    N += histogram[i];
                    i++;
                    W++;

                    l = true;
                    while (vB >= histogram[i])
                    {
                        vB = histogram[i];
                        W++;
                        N += histogram[i];
                        i++;
                    }

                    //Calculate peakiness
                    peakiness = W == 0 || P == 0
                        ? 0
                        : (1 - (double)((vA + vB) / (2.0 * P))) * (1 - ((double)N / (double)(W * P)));

                    if (peakiness > peakinessThres & !valleys.Contains(j))
                    {
                        //peaks.Add(peak);                        
                        valleys.Add(j);
                        valleys.Add(i - 1);
                    }

                    j = i - 1;
                }
            }
            catch (Exception)
            {
                if (l)
                {
                    vB = histogram[255];

                    peakiness = (1 - (double)((vA + vB) / (2.0 * P))) * (1 - ((double)N / (double)(W * P)));

                    if (peakiness > peakinessThres)
                        valleys.Add(255);

                    //peaks.Add(255);
                    return valleys;
                }
            }

            //if(!valleys.Contains(255))
            //    valleys.Add(255);

            return valleys;
        }

        static int GetLastValley(ReadOnlySpan<int> histogram, int currentPeak, Span<(int index, int value)> peaks)
        {
            if (currentPeak == histogram.Length - 1) return currentPeak;
            if (currentPeak == peaks[peaks.Length - 1].index)
                return currentPeak + LocalMinima(histogram.Slice(currentPeak, histogram.Length - currentPeak)).Index;

            int nextPeak = -1;
            for (int i = 0; i < peaks.Length - 1; i++)
            {
                if (peaks[i].index == currentPeak)
                    nextPeak = peaks[i + 1].index;
            }
            if (nextPeak == -1)
                throw new IndexOutOfRangeException("Not Found currentPeak to the peaks array");
            return currentPeak + LocalMinima(
                histogram.Slice(currentPeak, nextPeak - currentPeak)
                ).Index;
        }


        static int GetFirstValley(ReadOnlySpan<int> histogram, int currentPeak, Span<(int index, int value)> peaks)
        {
            if (currentPeak == 0) return 0;
            if (currentPeak == peaks[0].index)
                return LocalMinima(histogram.Slice(0, currentPeak)).Index;
            int previousPeak = -1;
            for (int i = 1; i < peaks.Length; i++)
            {
                if (peaks[i].index == currentPeak)
                    previousPeak = peaks[i - 1].index;
            }
            if (previousPeak == -1)
                throw new IndexOutOfRangeException("Not Found currentPeak to the peaks array");
            return previousPeak + LocalMinima(
                histogram.Slice(previousPeak, currentPeak - previousPeak)
                ).Index;
        }

        static int GetFirstValleyFromIndex(ReadOnlySpan<int> histogram, int currentPeakIndex, Span<(int index, int value)> peaks)
        {
            if (currentPeakIndex == 0)
                return LocalMinima(histogram.Slice(0, peaks[currentPeakIndex].index)).Index;
            int previousPeak = peaks[currentPeakIndex - 1].index;

            return previousPeak + LocalMinima(
                histogram.Slice(previousPeak, peaks[currentPeakIndex].index - previousPeak)
                ).Index;
        }

        static int GetLastValleyFromIndex(ReadOnlySpan<int> histogram, int currentPeakIndex, Span<(int index, int value)> peaks)
        {
            int currentPeak = peaks[currentPeakIndex].index;
            if (currentPeakIndex == peaks.Length - 1)
                return currentPeak + LocalMinima(histogram.Slice(currentPeak, histogram.Length - currentPeak)).Index;

            int nextPeak = peaks[currentPeakIndex + 1].index;
            return currentPeak + LocalMinima(
                histogram.Slice(currentPeak, nextPeak - currentPeak)
                ).Index;
        }

        static (int index, int value)[] GetPeaks(ReadOnlySpan<int> histogram, int interval)
        {
            var peaks = new List<(int index, int value)>();
            for (int i = 0; i < histogram.Length; i += interval)
            {

                var array = histogram.Slice(i,
                    i + interval >= histogram.Length ? histogram.Length - i - 1 : interval
                    );
                if (array.Length == 0) continue;
                (int index, int value) = LocalMaxima(array);
                peaks.Add((i + index, value));
            }
            return peaks.ToArray();
        }

        static Rectangle MergeCCs(Rectangle[] CCs)
        {
            int X = CCs[0].X, Y = CCs[0].Y, Right = CCs[0].Right, Bottom = CCs[0].Bottom;
            for (int i = 0; i < CCs.Length; i++)
            {
                if (CCs[i].X < X)
                    X = CCs[i].X;
                if (CCs[i].Y < Y)
                    Y = CCs[i].Y;
                if (CCs[i].Right > Right)
                    Right = CCs[i].Right;
                if (CCs[i].Bottom > Bottom)
                    Bottom = CCs[i].Bottom;
            }
            return new Rectangle(X, Y, Right - X, Bottom - Y);
        }

        static (int start, int end) GetWordPeakBoundaries(Span<(int index, int value)> peaks, int wordLength)
        {
            var costs = new List<(int start, int end, float cost)>();
            int maxValue = 0;
            foreach (var (_, value) in peaks)
                if (value > maxValue)
                    maxValue = value;
            (float normalizeDiff, float normalizeValue) = GetNormalize(peaks, maxValue);
            for (int slide = wordLength - 1; slide <= wordLength + 1; slide++)
            {
                for (int start = 0; start < peaks.Length - slide; start++)
                {
                    float cost = CalculateCost(peaks.Slice(start, slide), maxValue, normalizeDiff, normalizeValue);
                    costs.Add((start, start + slide - 1, cost));
                }

            }
            var minCost = costs.MinBy(x => x.cost).OrderBy(x => x.start - x.end - wordLength).First();
            return (minCost.start, minCost.end);
        }
        static List<int> CalculateDiffs(List<int> valleys)
        {
            var diffs = new List<int>();
            for (int i = 1; i < valleys.Count(); i++)
            {
                diffs.Add(Math.Abs(valleys[i] - valleys[i - 1]));
            }
            return diffs;
        }
        static List<Rectangle> GetWordsBetweenValleys(ReadOnlySpan<int> histogram, int interval, Rectangle row)
        {

            var valleys = GetValleysDirect(histogram, interval);

            int previousValleys = valleys[0].index;
            var rects = new List<Rectangle>();
            for (int p = 1; p < valleys.Count(); p++)
            {
                rects.Add(new Rectangle(row.X + previousValleys, row.Y, valleys[p].index - previousValleys, row.Height));
                previousValleys = valleys[p].index;
                if (p == valleys.Length - 1)
                    rects.Add(new Rectangle(row.X + previousValleys, row.Y, row.Width - previousValleys, row.Height));
            }


            return rects;
        }

        #endregion
    }
}
