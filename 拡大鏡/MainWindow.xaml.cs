using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace 拡大鏡
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = data;

            getRange = GetRange.show(data);

            timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 0, 0, 10);
            timer.Tick += delegate
            {
                getRange.setImage();
            };
            timer.Start();
        }

        public static Point dpi = new Point(0, 0);

        MainViewModel data = new MainViewModel();
        GetRange getRange;

        DispatcherTimer timer;

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState != MouseButtonState.Pressed) return;
            DragMove();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnSetting_Click(object sender, RoutedEventArgs e)
        {
            Topmost = false;
            SettingWindow.show(data);
            Topmost = true;
        }

        private void Window_SourceInitialized(object sender, EventArgs e)
        {
            var dpi = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
            data.dpiX = dpi.M11;
            data.dpiY = dpi.M22;
        }
    }
}
