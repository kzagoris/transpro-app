using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.Models
{
    internal class XYCutStagedState
    {
        internal class ValleyInfo
        {
            public int Row { get; set; }
            public int Position { get; set; }
            public bool IsCorrect { get; set; }
        }
        public enum XYCutStage { Region, Line, Valley, Word }
        public XYCutStage CurrentStage { get; set; }
        public Dictionary<int, Rectangle> Rows { get; set; }
        public IEnumerable<WordInfo> Words { get; set; }
        public Rectangle Region { get; set; }
        public Dictionary<int, ValleyInfo> Valleys { get; set; }

        public Image<Gray, byte> CurrentImage { get; set; }
    }
}
