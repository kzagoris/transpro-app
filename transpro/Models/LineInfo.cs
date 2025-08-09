using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.Models
{
    public class LineInfo
    {
        public int Id { get; set; }
        public Rectangle Rect { get; set; }
        public int RegionId { get; set; }

        public static IEnumerable<LineInfo> GetLinesFromRects(IEnumerable<Rectangle> Rects)
        {
            return Rects.Select((r, index) => new LineInfo
            {
                Id = index,
                Rect = r,
            });
        }

        public static IEnumerable<LineInfo> GetLinesFromRects(Dictionary<int, Rectangle> Rows)
        {
            return Rows.Select((r, index) => new LineInfo
            {
                Id = r.Key,
                Rect = r.Value,
            });
        }

    }
}
