using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace 拡大鏡
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private BitmapSource _Image = null;
        public BitmapSource Image
        {
            get { return _Image; }
            set { _Image = value; OnPropertyChanged(); }
        }

        public int Width { get { return (int)(PixelWidth * Rate / dpiX + 2); } set { } }
        public int Height { get { return (int)(PixelHeight * Rate / dpiY + 2); } set { } }

        private int _PixelWidth = 100;
        public int PixelWidth
        {
            get { return _PixelWidth; }
            set { _PixelWidth = value; OnPropertyChanged(); OnPropertyChanged("Width"); OnPropertyChanged("WindowPixelWidth"); }
        }

        private int _PixelHeight = 100;
        public int PixelHeight
        {
            get { return _PixelHeight; }
            set { _PixelHeight = value; OnPropertyChanged(); OnPropertyChanged(); OnPropertyChanged("Height"); OnPropertyChanged("WindowPixelHeight"); }
        }

        public double WindowPixelWidth { get { return PixelWidth / dpiX + 2; } set { } }

        public double WindowPixelHeight { get { return PixelHeight / dpiY + 2; } set { } }

        private double _Rate = 2;
        public double Rate
        {
            get { return _Rate; }
            set
            {
                _Rate = value;
                OnPropertyChanged();
                int w = PixelWidth;
                PixelWidth = w + 1;
                PixelWidth = w;
                int h = PixelHeight;
                PixelHeight = h + 1;
                PixelHeight = h;
            }
        }

        private double _dpiX = 1;
        public double dpiX
        {
            get { return _dpiX; }
            set { _dpiX = value; OnPropertyChanged(); OnPropertyChanged("Width"); OnPropertyChanged("WindowPixelWidth"); }
        }

        private double _dpiY = 1;
        public double dpiY
        {
            get { return _dpiY; }
            set { _dpiY = value; OnPropertyChanged(); OnPropertyChanged("Height"); OnPropertyChanged("WindowPixelHeight"); }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
