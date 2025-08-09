using MaterialDesignColors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Transpro
{
    static class WordRectTheme
    {
        public static Brush DefaultColor = new SolidColorBrush(SwatchHelper.Lookup[(MaterialDesignColor)PrimaryColor.LightBlue]);
        public static Brush LockedColor = new SolidColorBrush(SwatchHelper.Lookup[(MaterialDesignColor)PrimaryColor.Green]);
        public static Brush SelectedColor = new SolidColorBrush(SwatchHelper.Lookup[(MaterialDesignColor)PrimaryColor.Red]);
    }
}
