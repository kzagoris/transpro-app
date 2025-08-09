using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Transpro.Models;

namespace Transpro.PAGE
{
    internal static class PageConverters
    {
        internal static PAGE2013.PcGtsType Convert(DocumentState State, string Filename, Size ImageSize)
        {
            if (State == null) return null;
            return new PAGE2013.PcGtsType()
            {
                Metadata = new PAGE2013.MetadataType
                {
                    Creator = "Transpro",
                    Created = DateTime.Today.ToUniversalTime()
                },
                Page = new PAGE2013.PageType
                {
                    imageFilename = Filename,
                    imageHeight = ImageSize.Height,
                    imageWidth = ImageSize.Width,
                    Items = GetRegions(State)
                }
            };
        }

        private static PAGE2013.TextRegionType[] GetRegions(DocumentState State) => State.Regions.Select(r =>
            new PAGE2013.TextRegionType
            {
                id = $"r{r.Key}",
                Coords = GetCoords(r.Value.Rect),
                TextLine = GetTextLines(State, r.Key),

            })
            .ToArray();

        private static PAGE2013.TextLineType[] GetTextLines(DocumentState State, int RegionId) =>
            State.Lines.Where(l => l.Value.RegionId == RegionId).Select(l =>
            new PAGE2013.TextLineType
            {
                Coords = GetCoords(l.Value.Rect),
                id = $"r{RegionId}l{l.Key}",
                Word = GetWords(State, RegionId, l.Key),
                TextEquiv = new PAGE2013.TextEquivType
                {
                    Unicode = TranscriptionInfo.GetTextLine(State.Transcription.Values, l.Key)
                }
            })
            .ToArray();


        private static PAGE2013.WordType[] GetWords(DocumentState State, int RegionId, int Lineid) =>
            State.Words.Where(w => w.Value.LineId == Lineid)
            .Select(w => new PAGE2013.WordType
            {
                id = $"r{RegionId}l{Lineid}w{w.Key}",
                Coords = GetCoords(w.Value.Rect),
                TextEquiv = new PAGE2013.TextEquivType
                {
                    Unicode = State.Transcription.ContainsKey(w.Value.TranscriptionId ?? -1)
                    ? State.Transcription[w.Value.TranscriptionId.Value].Text
                    : string.Empty
                }
            }).ToArray();

        private static PAGE2013.CoordsType GetCoords(Rectangle Rect) => new PAGE2013.CoordsType
        {
            points = $"{Rect.X},{Rect.Y} {Rect.Right},{Rect.Y} {Rect.Right},{Rect.Bottom} {Rect.X},{Rect.Bottom}"
        };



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
                using TextWriter tw = new StreamWriter(xmlFilename, false, Encoding.UTF8);
                xmlser.Serialize(tw, PAGEFormatInfo, ns);
            }
            else
            {
                using TextWriter tw = new StreamWriter(xmlFilename, false, Encoding.UTF8);
                xmlser.Serialize(tw, PAGEFormatInfo);
            }

        }
    }
}
