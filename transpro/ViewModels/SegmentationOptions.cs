using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Transpro.ViewModels
{
    class SegmentationOptions : DependencyObject
    {

        public float Iterations { get; set; }
        public float KernelSizeX { get; set; }
        public float KernelSizeY { get; set; }
        public float FilteringWidth { get; set; }
        public float FilteringHeight { get; set; }
        public float Overlapping { get; set; }
        public float ARLSA_a { get; set; }
        public float ARLSA_c { get; set; }
        public float ARLSA_Th { get; set; }

        public SegmentationOptions() : base()
        {
            Iterations = 1;
            KernelSizeX = 5;
            KernelSizeY = 5;
            Overlapping = 0.3f;
            FilteringWidth = 3;
            FilteringHeight = 3;
            ARLSA_a = 0.6f;
            ARLSA_c = 0.2f;
            ARLSA_Th = 3.5f;
        }
    }
}
