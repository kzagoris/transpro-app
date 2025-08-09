using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using Transpro.Models;
using MoreLinq;
using Newtonsoft.Json;
using Emgu.CV;
using Emgu.CV.Structure;

namespace Transpro
{
    public class Structures
    {
        public Dictionary<int, TranscriptionInfo> Transcription;
        public Dictionary<int, int> WordToTranscription;
        public Dictionary<int, int> TranscriptionToWord;
        public Dictionary<int, WordInfo> Words;
        public Dictionary<int, LineInfo> Lines;
        public Dictionary<int, RegionInfo> Regions { get; set; }
        public event EventHandler<IEnumerable<WordInfo>> WordRectsChanged;
        public event EventHandler<string[][]> TranscriptionChanged;
        public event EventHandler<int> WordUpdated;
        public ObservableCollection<WordInfo> TextViews;
        public bool GuidedResize = false;
        public Image<Bgra, byte> CurrentOriginalImage;
        public Image<Gray, byte> CurrentBinarizationImage;
        public Structures(string TextFileName, IEnumerable<LineInfo> LineInfos, IEnumerable<WordInfo> WordInfos, Image<Bgra, byte> CurrentOriginalImage)
        {
            this.CurrentOriginalImage = CurrentOriginalImage ?? throw new ArgumentNullException(nameof(CurrentOriginalImage), "Image is null");
            var myBin = new Binarization.GPP();
            using var _image = CurrentOriginalImage.Convert<Bgr, byte>();
            CurrentBinarizationImage = myBin.Apply(_image);
            //Load the TextInfoStructure 
            if (!string.IsNullOrEmpty(TextFileName) && File.Exists(TextFileName))
            {
                Transcription = TranscriptionInfo.GetTranscriptionInfos(LoadTextFile(TextFileName))
                     .ToDictionary(k => k.Id, v => v);
            }
            // Calculate the Word Info Structure
            Words = WordInfos.
                ToDictionary(k => k.Id, v => v);
            Lines = LineInfos.ToDictionary(k => k.Id, v => v);
            WordRectsChanged?.Invoke(this, Words.Values);
            CreateTextViews();

        }

        public Structures(string SavedStateFullPath, Image<Bgra, byte> CurrentOriginalImage)
        {
            this.CurrentOriginalImage = CurrentOriginalImage
                ?? throw new ArgumentNullException(nameof(CurrentOriginalImage), "Image is null");
            var myBin = new Binarization.GPP();
            using var _image = CurrentOriginalImage.Convert<Bgr, byte>();
            CurrentBinarizationImage = myBin.Apply(_image);
            (Transcription, WordToTranscription, TranscriptionToWord, Words, Lines, Regions) =
                DocumentState.Load(SavedStateFullPath);

            WordRectsChanged?.Invoke(this, Words.Values);
            CreateTextViews();
            GuidedResize = MainWindow.CurrentMainWindowModel?.GuidedResize ?? false;
        }



        public void LoadTranscription(string[] TextLines)
        {
            Transcription = TranscriptionInfo.GetTranscriptionInfos(LoadTextFileFromLines(TextLines))
                    .ToDictionary(k => k.Id, v => v);
        }

        public int GetNumberTextLines() => Transcription?.Values.Count == 0
            ? 0
            : Transcription?.Values?.Max(x => x.LineIndex) + 1 ?? 0;

        public string[][] GetTexts() => Transcription?.Values
            .GroupBy(x => x.LineIndex)
            .OrderBy(x => x.Key)
            .Select(x => x.Select(y => y.Text).ToArray())
            .ToArray() ?? Array.Empty<string[]>();
        public int[] GetNumberWords() => Transcription?.Values
            .GroupBy(x => x.LineIndex)
            .OrderBy(x => x.Key)
            .Select(x => x.Max(w => w.WordIndex) + 1)
            .ToArray() ?? Array.Empty<int>();

        public (int Length, int CharacterIndex)[][] GetCharactersNumber() => Transcription.Values
            .GroupBy(x => x.LineIndex)
            .OrderBy(x => x.Key)
            .Select(x => x.OrderBy(y => y.WordIndex).Select(w => (w.Text.Length, w.CharacterIndex)).ToArray())
            .ToArray();

        private void CreateTextViews()
        {
            if (Words?.Count() == 0 || Transcription == null)
                return;

            (PointF centerWordsPoint, SizeF deviation) = WordInfo.NormalizeCentroids(ref Words);
            PointF centerTranscriptionPoint = TranscriptionInfo.NormalizeCentroids(ref Transcription);
            float meanTextLength = (float)Transcription.Average(x => x.Value.Text.Length);
            float meanRectWidth = (float)Words.Average(x => x.Value.Rect.Width);

            float widthPerCharacter = meanRectWidth / meanTextLength;
            meanRectWidth = (float)Words.Where(x => x.Value.Rect.Width >= widthPerCharacter).Average(x => x.Value.Rect.Width);
            widthPerCharacter = meanRectWidth / meanTextLength + 1;

            int numberLines = Transcription.Max(x => x.Value.LineIndex) + 1;
            float heightPerLine = (Words.Max(x => x.Value.Rect.Top) - Words.Min(x => x.Value.Rect.Top)) / numberLines;

            var idealWords = TranscriptionInfo.GetIdealWords(Transcription.Values, centerWordsPoint.X, centerWordsPoint.Y, deviation.Width, deviation.Height, widthPerCharacter, heightPerLine);
            TextViews = new ObservableCollection<WordInfo>(idealWords);
            TranscriptionChanged?.Invoke(this, GetTexts());
        }





        public void UpdateWordInfo(IEnumerable<WordInfo> NewWords, bool IsStagedSegmentation)
        {
            if (IsStagedSegmentation)
                return;
            var wordsNotRemoved = Words.Values.Where(x => x.Locked);
            int maxId = !wordsNotRemoved.Any() ? 1 : wordsNotRemoved.Max(x => x.Id) + 1;
            var newWords = NewWords.Where(n =>
            {
                foreach (var w in wordsNotRemoved)
                {
                    if (!n.Rect.IntersectsWith(w.Rect)) continue;
                    var r = Rectangle.Intersect(n.Rect, w.Rect);
                    var areaR = r.Width * r.Height;
                    var areaW = w.Rect.Width * w.Rect.Height;
                    var areaN = n.Rect.Width * n.Rect.Height;
                    if (areaR / (float)areaW > 0.2 || areaR / (float)areaN > 0.2)
                        return false;
                }
                return true;
            }).ToArray();
            for (int i = 0; i < newWords.Length; i++)
                newWords[i].Id = ++maxId;
            Words = wordsNotRemoved.Concat(newWords).Where(x => x.Rect.Width > 0).ToDictionary(k => k.Id, v => v);
            WordRectsChanged?.Invoke(this, Words.Values);
        }

        public void AddLinesInfo(IEnumerable<LineInfo> Lines)
        {
            this.Lines = Lines.ToDictionary(k => k.Id, v => v);
        }

        public void AddWordRect()
        {
            int newId = Words.Values.Max(x => x.Id) + 1;
            Words.Add(newId, new WordInfo
            {
                Id = newId,
                Rect = new Rectangle(10, 10, 100, 100)
            });
            WordRectsChanged?.Invoke(this, Words.Values);
        }

        public void ForceUpdate()
        {
            WordRectsChanged?.Invoke(this, Words.Values);
            TranscriptionChanged?.Invoke(this, GetTexts());
        }

        public void SetNewRect(int wordId, System.Drawing.Rectangle Rect, RectangleAction Action)
        {
            Words.TryGetValue(wordId, out var word);
            if (word == null) return;
            if (GuidedResize && Action == RectangleAction.Resize)
                Rect = ImageFunctions.SmartResize(CurrentBinarizationImage, Rect);
            word.Rect = Rect;
            word.Locked = true;

            WordUpdated?.Invoke(this, wordId);
        }

        public bool? ToggleLocking(int wordId, bool Update = false)
        {
            Words.TryGetValue(wordId, out var word);
            if (word == null) return null;
            word.Locked = !word.Locked;
            if (Update) WordUpdated?.Invoke(this, wordId);
            return word.Locked;
        }
        public bool? IsLocked(int wordId)
        {
            Words.TryGetValue(wordId, out var word);
            if (word == null) return null;
            return word.Locked;
        }

        public void MergeWords(IEnumerable<int> wordsId, bool Update = true)
        {
            var words = wordsId
                .Select(id => Words.ContainsKey(id) ? Words[id] : null)
                .Where(w => w != null);

            if (words.Count() <= 1) return;
            int x = words.Min(x => x.Rect.X);
            int y = words.Min(x => x.Rect.Y);
            int right = words.Max(x => x.Rect.Right);
            int bottom = words.Max(x => x.Rect.Bottom);
            WordInfo newWord = new WordInfo
            {
                Rect = new Rectangle(x, y, Math.Abs(right - x), Math.Abs(bottom - y)),
                Locked = true,
                Id = words.First().Id,
            };
            DeleteWords(wordsId, false);
            Words.Add(newWord.Id, newWord);
            if (Update) ForceUpdate();
        }

        public void DeleteWords(IEnumerable<int> wordsId, bool Update = true)
        {
            if (!wordsId.Any()) return;
            var transcriptionsId = wordsId
                .Select(id => WordToTranscription?.ContainsKey(id) == true ? WordToTranscription[id] : -1)
                .Where(id => id >= 0);
            wordsId.ForEach(x =>
            {
                if (Words.ContainsKey(x)) Words.Remove(x);
                if (WordToTranscription?.ContainsKey(x) == true)
                    WordToTranscription.Remove(x);
            });
            transcriptionsId.ForEach(x => TranscriptionToWord.Remove(x));
            if (Update) ForceUpdate();
        }

        public void MatchText()
        {
            if ((!Words?.Any() ?? false) || (!Transcription?.Any() ?? false)) return;
            TranscriptionToWord = new Dictionary<int, int>();
            WordToTranscription = new Dictionary<int, int>();
            (PointF centerWordsPoint, SizeF deviation) = WordInfo.NormalizeCentroids(ref Words);
            PointF centerTranscriptionPoint = TranscriptionInfo.NormalizeCentroids(ref Transcription);
            Lines = DocumentState.GetLinesFromWords(Words);


            var numberLines = GetNumberTextLines();
            for (int l = 0; l < numberLines; l++)
            {
                var mytranscriptions = Transcription.Where(x => x.Value.LineIndex == l && x.Value.Text.Length > 0);
                var mywords = Words.Where(x => x.Value.LineId == l);
                if (!mywords.Any())
                    continue;
                float meanTextLength = (float)mytranscriptions.Average(x => x.Value.Text.Length);
                float meanRectWidth = (float)mywords.Average(x => x.Value.Rect.Width);
                float widthPerCharacter = meanRectWidth / meanTextLength;
                meanRectWidth = (float)mywords.Where(x => x.Value.Rect.Width >= widthPerCharacter).Average(x => x.Value.Rect.Width);
                widthPerCharacter = meanRectWidth / meanTextLength + 1;
                var words = mywords.OrderBy(w => w.Value.NormalizedCentroid.X).Select(w => w.Key);
                var texts = mytranscriptions.Where(x => x.Value.Text.Length > 0).OrderBy(t => t.Value.NormalizedCentroid.X).Select(t => t.Key);
                var distances = texts.ToDictionary(k => k, text => words.Select(id => new
                {
                    Distance = Words[id].NormalizedCentroid.X - Transcription[text].NormalizedCentroid.X,
                    Value = Math.Abs(Words[id].Rect.Width - Transcription[text].Text.Length * widthPerCharacter),
                    WordId = id
                }));

                foreach (var d in distances)
                {
                    var textId = d.Key;
                    //var orderedWord = d.Value.OrderBy(x => x.Distance / maxDistance + x.Value / maxValue).Select(x=> x.WordId);
                    var positionByDistance = d.Value.OrderBy(x => x.Distance).Select((x, index) => new { position = index, wordId = x.WordId }).ToDictionary(k => k.wordId, v => v.position);
                    //var positionByValue = d.Value.OrderBy(x => x.Value).Select((x, index) => new { position = index, wordId = x.WordId }).ToDictionary(k => k.wordId, v => v.position);
                    //foreach (var key in positionByDistance.Keys.ToList())
                    //{
                    //    positionByDistance[key] += positionByValue[key];
                    //}

                    var orderedWord = positionByDistance.OrderBy(x => x.Value);
                    foreach (var wordId in orderedWord)
                    {
                        if (WordToTranscription.ContainsKey(wordId.Key)) continue;
                        TranscriptionToWord.Add(textId, wordId.Key);
                        WordToTranscription.Add(wordId.Key, textId);
                        Words[wordId.Key].TranscriptionId = textId;
                        Words[wordId.Key].Transcription = Transcription[textId];
                        break;
                    }
                }

            }











            WordRectsChanged?.Invoke(this, Words.Values);

        }

        static string[][] LoadTextFile(string Filename) => LoadTextFileFromLines(File.ReadAllLines(Filename));

        static float EuclideanDistance(PointF a, PointF b) => (a.X - b.X) * (a.X - b.X) + 1.5f * (a.Y - b.Y) * (a.Y - b.Y);

        static float L1Distance(PointF a, PointF b) => a.X - b.X + a.Y - b.Y;

        static string[][] LoadTextFileFromLines(string[] Lines) => Lines
                 .Select(x => x.Split(' ').Select(y => y.Trim()).ToArray()
                 ).ToArray();





        public void SaveState(string FileName) => CurrentSavedState.Save(FileName);

        internal DocumentState CurrentSavedState => new DocumentState
        {
            Transcription = Transcription,
            TranscriptionToWord = TranscriptionToWord,
            Words = Words,
            WordToTranscription = WordToTranscription,
            Lines = Lines,
            Regions = Regions
        };





    }
}
