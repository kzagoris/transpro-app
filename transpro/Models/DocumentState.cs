using MoreLinq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.Models
{
    class DocumentState
    {
        public Dictionary<int, TranscriptionInfo> Transcription { get; set; }
        public Dictionary<int, int> WordToTranscription { get; set; }
        public Dictionary<int, int> TranscriptionToWord { get; set; }
        public Dictionary<int, WordInfo> Words { get; set; }
        public Dictionary<int, LineInfo> Lines { get; set; }
        public Dictionary<int, RegionInfo> Regions { get; set; }

        public void Deconstruct(
            out Dictionary<int, TranscriptionInfo> Transcription,
            out Dictionary<int, int> WordToTranscription,
            out Dictionary<int, int> TranscriptionToWord,
            out Dictionary<int, WordInfo> Words,
            out Dictionary<int, LineInfo> Lines,
            out Dictionary<int, RegionInfo> Regions
            )
        {
            Transcription = this.Transcription;
            WordToTranscription = this.WordToTranscription;
            TranscriptionToWord = this.TranscriptionToWord;
            Words = this.Words;
            Lines = this.Lines;
            Regions = this.Regions;
        }
        public void Save(string FileName) => File.WriteAllText(FileName, JsonConvert.SerializeObject(this));

        public static DocumentState Load(string FileName)
        {
            var state = JsonConvert.DeserializeObject<DocumentState>(File.ReadAllText(FileName));
            var words = state.Words;
            var transcriptions = state.Transcription;
            if (state.Regions == null)
                state.Regions = GetRegionsFromWords(words);
            if (state.Lines == null)
                state.Lines = GetLinesFromWords(words);
            TranscriptionInfo.NormalizeCentroids(ref transcriptions);
            WordInfo.NormalizeCentroids(ref words);
            WordInfo.PopulateTranscriptions(ref words, transcriptions);
            state.Words = words;
            state.Transcription = transcriptions;
            return state;
        }

        public static void Save(string Filename, DocumentState state) => state.Save(Filename);



        private static Dictionary<int, RegionInfo> GetRegionsFromWords(Dictionary<int, WordInfo> Words)
        {
            if (!Words.Any()) return new Dictionary<int, RegionInfo>();
            int x = Words.Values.Min(x => x.Rect.X);
            int y = Words.Values.Min(x => x.Rect.Y);
            int width = Words.Values.Max(x => x.Rect.Right) - x;
            int height = Words.Values.Max(x => x.Rect.Bottom) - y;
            return new Dictionary<int, RegionInfo>
            {
                {
                    0,
                    new RegionInfo
                    {
                        Id = 0,
                        Rect = new Rectangle(x,y,width, height)
                    }
                }
            };
        }
        public static Dictionary<int, LineInfo> GetLinesFromWords(Dictionary<int, WordInfo> Words)
        {
            if (!Words.Any()) return new Dictionary<int, LineInfo>();
            var linesWords = new List<(int lineId, WordInfo word)>();
            var isSet = new HashSet<int>();
            int id = -1;
            //using var file = File.CreateText("overlapping.txt");
            void ConnectedWords(WordInfo centralWord)
            {
                if (isSet.Contains(centralWord.Id)) return;
                isSet.Add(centralWord.Id);
                linesWords.Add((id, centralWord));
                //file.WriteLine($"Word:{centralWord.Id}");
                centralWord.LineId = id;
                var enlardedRect = new Rectangle(
                   (int)(centralWord.Rect.X - 2 * Math.Max(centralWord.Rect.Width, 50)),
                    centralWord.Rect.Y,
                    5 * Math.Max(centralWord.Rect.Width, 50), centralWord.Rect.Height
                    );
                var connected = Words
                    .Where(w => !isSet.Contains(w.Value.Id) && w.Value.Id != centralWord.Id)
                    //.OrderBy(x => centralWord.Rect.X - x.Value.Rect.X + centralWord.Rect.Y - x.Value.Rect.Y)
                    .Where(w =>
                    {
                        var intersect = Rectangle.Intersect(w.Value.Rect, enlardedRect);
                        if (intersect.IsEmpty) return false;
                        var ToArea = Math.Min(centralWord.Rect.Width * centralWord.Rect.Height, w.Value.Rect.Width * w.Value.Rect.Height);
                        //var union = Rectangle.Union(centralWord.Rect, w.Value.Rect);
                        //var ToArea = w.Value.Rect.Width * w.Value.Rect.Height;
                        //var ToArea = union.Width * union.Height;
                        var overlapping = (intersect.Width * intersect.Height) / ((float)ToArea);
                        //file.WriteLine($"{overlapping.ToString()} ({centralWord.Id}->{w.Value.Id})");

                        return overlapping > 0.33;
                    });




                connected.ForEach(c => ConnectedWords(c.Value));
            }

            foreach (var word in Words.Values.OrderBy(x => x.Rect.X))
            {
                if (isSet.Contains(word.Id)) continue;
                id++;

                ConnectedWords(word);
            }
            var groupedLinesWords = linesWords.GroupBy(x => x.lineId);
            //using var lineFile = File.CreateText("lines.txt");
            //groupedLinesWords.ForEach(g => lineFile.WriteLine($"{g.Key}:{String.Join(",", g.OrderBy(x => x.word.Rect.X).Select(x => x.word.Id))}"));

            var dictionaryLinesWords = groupedLinesWords.ToDictionary(k => k.Key, v => v.Select(w => w.word));

            // Find the Max Rect.Top per line and then recreated the lineId based on Word Rect.Top Order
            var correctOrderedLineWords =
                groupedLinesWords.SelectMany(x => x.MaxBy(w => w.word.Rect.Top))
                .OrderBy(w => w.word.Rect.Top)
                .DistinctBy(x => x.lineId)
                .SelectMany((w, index) => dictionaryLinesWords[w.lineId].Select(wordInfo => (lineId: index, word: wordInfo)));

            IEnumerable<(int lineId, WordInfo word)> temp1 = groupedLinesWords.SelectMany(x => x.MaxBy(w => w.word.Rect.Top).Take(1))
                .OrderBy(w => w.word.Rect.Top)
                .DistinctBy(x => x.lineId);

            //lineFile.WriteLine("Corrected Order");
            //correctOrderedLineWords.GroupBy(x => x.lineId).ForEach(g => lineFile.WriteLine($"{g.Key}:{String.Join(",", g.OrderBy(x => x.word.Rect.X).Select(x => x.word.Id))}"));

            foreach ((int lineId, WordInfo word) in correctOrderedLineWords)
            {
                Words[word.Id].LineId = lineId;
            }

            return correctOrderedLineWords.GroupBy(x => x.lineId).ToDictionary(k => k.Key, v => new LineInfo
            {
                Id = v.Key,
                Rect = MergeRectangles(v.Select(x => x.word.Rect)),
                RegionId = 0
            });


        }

        private static Rectangle MergeRectangles(IEnumerable<Rectangle> words)
        {
            int X = words.Min(w => w.X);
            int Y = words.Min(w => w.Y);
            int right = words.Max(w => w.Right);
            int bottom = words.Max(w => w.Bottom);
            return new Rectangle(X, Y, right - X, bottom - Y);
        }
    }
}
