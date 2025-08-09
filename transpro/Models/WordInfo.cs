using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using Newtonsoft.Json;

namespace Transpro.Models
{


    public class CustomRect : INotifyPropertyChanged
    {
        private int x;
        private int y;
        private int width;
        private int height;

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged(string propertyName) =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public int X
        {
            get => x; set
            {
                x = value;
                NotifyPropertyChanged(nameof(X));
            }
        }
        public int Y
        {
            get => y; set
            {
                y = value;
                NotifyPropertyChanged(nameof(Y));
            }
        }
        public int Width
        {
            get => width; set
            {
                width = value;
                NotifyPropertyChanged(nameof(Width));
            }
        }
        public int Height
        {
            get => height; set
            {
                height = value;
                NotifyPropertyChanged(nameof(Height));
            }
        }
        public CustomRect(Rectangle Rect)
        {
            X = Rect.X;
            Y = Rect.Y;
            Width = Rect.Width;
            Height = Rect.Height;

        }

        public Rectangle GetRectangle() => new Rectangle(x, y, width, height);
    }


    public class WordInfo : INotifyPropertyChanged
    {
        private Rectangle rect;

        public int Id { get; set; }
        public int LineId { get; set; }
        public int? TranscriptionId { get; set; }
        public Rectangle Rect
        {
            get => rect;
            set
            {
                rect = value;
                NotifyPropertyChanged(nameof(Rect));
            }
        }
        [JsonIgnore]
        public PointF Centroid { get; set; }
        [JsonIgnore]
        public PointF NormalizedCentroid { get; set; }
        public bool Locked { get; set; } = false;

        [JsonIgnore]
        public TranscriptionInfo Transcription { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public static WordInfo[] GetWordsFromPage(PAGE.PAGE2013.PcGtsType PageFile)
        {
            return Array.Empty<WordInfo>();
        }
        public void NotifyPropertyChanged(string propertyName) =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));



        public static IEnumerable<WordInfo> GetWordsFromRects(IEnumerable<Rectangle> Rects)
        {
            return Rects.Select((r, index) => new WordInfo
            {
                Id = index,
                Rect = r,
            });
        }


        public static PointF GetCenterOfGravity(Rectangle Rect) => new PointF(Rect.Left + (Rect.Right - Rect.Left) / 2f, Rect.Top + (Rect.Bottom - Rect.Top) / 2f);



        public static (PointF Center, SizeF Deviation) NormalizeCentroids(ref Dictionary<int, WordInfo> Words)
        {
            if (Words == null || !Words.Any())
                return (PointF.Empty, SizeF.Empty);
            foreach (var w in Words)
                w.Value.Centroid = GetCenterOfGravity(w.Value.Rect);

            float averageX = Words.Average(x => x.Value.Centroid.X);
            float averageDeviationX = Words.Average(x => Math.Abs(averageX - x.Value.Centroid.X));

            float averageY = Words.Average(y => y.Value.Centroid.Y);
            float averageDeviationY = Words.Average(y => Math.Abs(y.Value.Centroid.Y - averageY));


            foreach (var w in Words)
            {
                w.Value.NormalizedCentroid = new PointF(
                   (w.Value.Centroid.X - averageX) / averageDeviationX,
                    (w.Value.Centroid.Y - averageY) / averageDeviationY
                    );
            }
            return (new PointF(averageX, averageY), new SizeF(averageDeviationX, averageDeviationY));
        }

        public static void PopulateTranscriptions(ref Dictionary<int, WordInfo> Words, Dictionary<int, TranscriptionInfo> Transcriptions)
        {
            if (Words == null || Transcriptions == null) return;
            foreach (var wordId in Words.Keys)
            {
                if (Words[wordId].TranscriptionId == null) continue;
                Words[wordId].Transcription = Transcriptions[Words[wordId].TranscriptionId.Value];
            }
        }



    }


}
