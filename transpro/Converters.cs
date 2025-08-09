using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Transpro
{

    internal class VisibilityOnSegmentationSelectionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string name = System.Convert.ToString(parameter).ToLowerInvariant();
            int segmentationId = (value as ViewModels.SegmentationInfo)?.Id ?? 1;
            switch (segmentationId)
            {
                case 0:
                    return GetVisibilityForRLSA(name);
                default:
                case 1:
                    return GetVisibilityForMorphology(name);
                case 2:
                    return GetVisibilityForXYCut(name);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        object GetVisibilityForXYCut(string name) => name switch
        {
            "arlsa_a" => Visibility.Collapsed,
            "arlsa_c" => Visibility.Collapsed,
            "arlsa_th" => Visibility.Collapsed,
            "iterations" => Visibility.Collapsed,
            "kernelsizex" => Visibility.Collapsed,
            "kernelsizey" => Visibility.Collapsed,
            "overlapping" => Visibility.Collapsed,
            "filtering" => Visibility.Visible,
            "pla_options" => Visibility.Collapsed,
            _ => Visibility.Collapsed,
        };

        object GetVisibilityForMorphology(string name) => name switch
        {
            "arlsa_a" => Visibility.Collapsed,
            "arlsa_c" => Visibility.Collapsed,
            "arlsa_th" => Visibility.Collapsed,
            "iterations" => Visibility.Visible,
            "kernelsizex" => Visibility.Visible,
            "kernelsizey" => Visibility.Visible,
            "overlapping" => Visibility.Visible,
            "filtering" => Visibility.Visible,
            "pla_options" => Visibility.Visible,
            _ => Visibility.Collapsed,
        };

        object GetVisibilityForRLSA(string name) => name switch
        {
            "arlsa_a" => Visibility.Visible,
            "arlsa_c" => Visibility.Visible,
            "arlsa_th" => Visibility.Visible,
            "iterations" => Visibility.Collapsed,
            "kernelsizex" => Visibility.Collapsed,
            "kernelsizey" => Visibility.Collapsed,
            "overlapping" => Visibility.Collapsed,
            "filtering" => Visibility.Collapsed,
            "pla_options" => Visibility.Visible,
            _ => Visibility.Collapsed,
        };
    }


    internal class UndoEnableConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return "False";
            return "True";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }



        #endregion
    }

    internal class VisibilityConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((bool)value)
                return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        #endregion
    }

    internal class SliderConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            /*double v = (double)value;
            double r = (v > 1) ? 2 * v : v;
            return r;*/
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        #endregion
    }



    internal class DecimalToString : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (System.Convert.ToSingle(value)).ToString("P2", CultureInfo.CurrentCulture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return System.Convert.ToString(value);
        }
    }


    internal class DescriptorDatabaseCreationCheck : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //return (value.ToString().Equals("[none]")) ? false : true;
            if (value == null) return false;
            return value.ToString().Length > 0 ? true : false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }





    internal class IImageToBitmapsource : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //return ImageFunctions.ToBitmapSource(
            //    value is Image<Bgr, byte> ? (value as Image<Bgr, byte>).Convert<Bgra, byte>() : value as Image<Bgra, byte>);
            if (value == null) return null;
            Image<Bgra, byte> ret;
            if (value is Image<Bgr, byte>)
                ret = (value as Image<Bgr, byte>).Convert<Bgra, byte>();
            else if (value is Image<Gray, byte>)
                ret = (value as Image<Gray, byte>).Convert<Bgra, byte>();
            else
                ret = value as Image<Bgra, byte>;

            var returnImg = HelperFunctions.ToBitmapSource(ret) ?? null;
            ret?.Dispose();
            return returnImg;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }





    internal class DisableColor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var v = value as bool?;
            Brush b = null;
            if (v == false)
                b = new SolidColorBrush(Colors.Gray);
            else
                b = new SolidColorBrush(Colors.Black);
            return b;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    internal class CorrectColor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var iscorrect = (bool)value;
            Brush b = null;
            if (iscorrect)
                b = new SolidColorBrush(Color.FromArgb(64, 0, 255, 0));
            return b;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }



}