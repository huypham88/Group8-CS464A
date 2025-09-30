using System;
using System.Collections.Generic;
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

namespace QuanLyVeMayBay
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnKhachHang_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new KhachHangControl();
        }

        private void BtnChuyenBay_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ChuyenBayControl();
        }

        private void BtnVeMayBay_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new VeMayBayControl();
        }

        private void BtnHoaDon_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new HoaDonControl();
        }

        private void BtnNguoiDung_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new NguoiDungControl();
        }

        private void btnThongKe_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ThongKeControl();
        }

        private void BtnCaiDat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CaiDatControl();
        }

        private void BtnThongTin_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ThongTinControl();
        }


        private void BtnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            // Ví dụ: quay lại màn hình đăng nhập
            DangNhap dangNhap = new DangNhap();
            dangNhap.Show();

            this.Close();
        }
    }
}
