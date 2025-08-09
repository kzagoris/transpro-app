using MoreLinq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.Models
{
    public class TranscriptionInfo
    {
        public int Id { get; set; }
        public int LineIndex { get; set; }

        /// <summary>
        /// Defines the Word index at current line 
        /// </summary>
        public int WordIndex { get; set; }
        /// <summary>
        /// Defines the character index at the beginning of the word (with the previous spaces that) at current line 
        /// </summary>
        public int CharacterIndex { get; set; }
        public string Text { get; set; }
        [JsonIgnore]
        public PointF NormalizedCentroid { get; set; }

        [JsonIgnore]
        public PointF Centroid
        {
            get => new PointF(
CharacterIndex + Text.Length / 2f,
LineIndex + 0.5f
);
        }

        /// <summary>
        /// Defines the index of the text editor component for a quicker highlight
        /// </summary>
        public int TextEditorIndex { get; set; }

        public static PointF NormalizeCentroids(ref Dictionary<int, TranscriptionInfo> Transcriptions)
        {
            //float maxY = Transcriptions.Max(x => x.Centroid.X);
            //float maxX = Transcriptions.Max(x => x.CharacterIndex + x.Text.Length / 2f);
            if (Transcriptions == null) return new PointF(-1, -1);
            float averageX = Transcriptions.Where(x => x.Value.Text.Length > 0).Average(x => x.Value.Centroid.X);
            float averageDeviationX = Transcriptions.Where(x => x.Value.Text.Length > 0).Average(x => Math.Abs(averageX - x.Value.Centroid.X));

            float averageY = Transcriptions.Where(x => x.Value.Text.Length > 0).Average(y => y.Value.Centroid.Y);
            float averageDeviationY = Transcriptions.Where(x => x.Value.Text.Length > 0).Average(y => Math.Abs(y.Value.Centroid.Y - averageY));



            foreach (var t in Transcriptions)
            {
                t.Value.NormalizedCentroid = new PointF(
                    (t.Value.Centroid.X - averageX) / averageDeviationX,
                    (t.Value.Centroid.Y - averageY) / averageDeviationY
                    );
            }
            return new PointF(averageX, averageY);
        }

        public static IEnumerable<TranscriptionInfo> GetTranscriptionInfos(string[][] Text)
        {
            var infos = new List<TranscriptionInfo>();
            int id = 0;
            int textEditorIndex = 0;
            for (int lineId = 0; lineId < Text.Length; lineId++)
            {
                var characterIndex = 0;
                for (int wordId = 0; wordId < Text[lineId].Length; wordId++)
                {
                    infos.Add(new TranscriptionInfo
                    {
                        Id = id++,
                        LineIndex = lineId,
                        WordIndex = wordId,
                        Text = Text[lineId][wordId],
                        CharacterIndex = characterIndex,
                        TextEditorIndex = textEditorIndex + characterIndex
                    });
                    characterIndex += Text[lineId][wordId].Length == 0
                        ? 3
                        : Text[lineId][wordId].Length + 1;

                }
                textEditorIndex += characterIndex + 2;
            }
            //CalculateNormalizedCentroids(ref infos);
            return infos;
        }

        public static IEnumerable<WordInfo> GetIdealWords(IEnumerable<TranscriptionInfo> Texts, float AverageX, float AverageY, float MaxDeviationX, float MaxDeviationY, float WidthPerCharacter, float HeightPerLine)
        {
            var idealWords = new List<WordInfo>();
            int id = 0;
            foreach (var text in Texts)
            {
                int width = (int)Math.Round(text.Text.Length * WidthPerCharacter);
                int height = (int)Math.Round(HeightPerLine);
                int x = (int)Math.Round(text.NormalizedCentroid.X * MaxDeviationX + AverageX - 0.5f * width);
                int y = (int)Math.Round(text.NormalizedCentroid.Y * MaxDeviationY + AverageY);

                var idealWord = new WordInfo()
                {
                    Id = ++id,
                    Rect = new Rectangle(x, y, width, height),
                    TranscriptionId = text.Id,
                    Transcription = text
                };

                idealWords.Add(idealWord);
            }
            return idealWords;
        }

        public static string GetTextLine(IEnumerable<TranscriptionInfo> Transcription, int LineId) =>
            string.Join(" ", Transcription.Where(x => x.LineIndex == LineId).OrderBy(x => x.CharacterIndex).Select(x => x.Text));
    }
}
