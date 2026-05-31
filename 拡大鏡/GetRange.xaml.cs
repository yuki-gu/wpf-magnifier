using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 拡大鏡
{
    /// <summary>
    /// GetRange.xaml の相互作用ロジック
    /// </summary>
    public partial class GetRange : Window
    {
        public GetRange()
        {
            InitializeComponent();
        }

        private MainViewModel data;

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState != MouseButtonState.Pressed) return;
            DragMove();
        }

        public void setImage()
        {
            Bitmap bmp = new Bitmap(data.PixelWidth, data.PixelHeight);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen((int)(Left * data.dpiX + 1), (int)(Top * data.dpiY + 1), 0, 0, bmp.Size);
                try
                {
                    data.Image = Imaging.CreateBitmapSourceFromHBitmap(
                    bmp.GetHbitmap(),
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message, "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public static GetRange show(MainViewModel data)
        {
            GetRange window = new GetRange();
            window.DataContext = data;
            window.data = data;
            window.Show();
            return window;
        }
    }
}
