using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace QuanLyVeMayBay
{
    public partial class ThongTinControl : UserControl
    {
        public ThongTinControl()
        {
            InitializeComponent();
        }

        private void BtnWebsite_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                //FileName = "https://www.abc.com",
                //UseShellExecute = true
            });
        }
    }
}
