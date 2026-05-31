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
using System.Windows.Shapes;

namespace 拡大鏡
{
    /// <summary>
    /// SettingWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class SettingWindow : Window
    {
        public SettingWindow()
        {
            InitializeComponent();
        }

        MainViewModel data;

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Cancel = true;
            Close();
        }

        private bool Cancel = false;

        public static void show(MainViewModel data)
        {
            int w = data.PixelWidth;
            int h = data.PixelHeight;
            double r = data.Rate;
            SettingWindow window = new SettingWindow();
            window.DataContext = data;
            window.data = data;
            window.ShowDialog();
            if (window.Cancel)
            {
                data.PixelWidth = w;
                data.PixelHeight = h;
                data.Rate = r;
            }
        }
    }

    public class SizeRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null) return new ValidationResult(false, "nullです");
            int v;
            if (int.TryParse((string)value, out v))
            {
                if (v <= 0) return new ValidationResult(false, "無効な値です");
                return new ValidationResult(true, null);
            }
            return new ValidationResult(false, "変換失敗");
        }
    }
}
