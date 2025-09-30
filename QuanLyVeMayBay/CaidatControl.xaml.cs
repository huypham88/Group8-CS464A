using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace QuanLyVeMayBay
{
    public partial class CaiDatControl : UserControl
    {
        public CaiDatControl()
        {
            InitializeComponent();
        }

        // Đổi mật khẩu
        private void BtnDoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            string mkCu = txtMatKhauCu.Password;
            string mkMoi = txtMatKhauMoi.Password;
            string mkNhapLai = txtNhapLaiMatKhau.Password;

            if (string.IsNullOrWhiteSpace(mkCu) || string.IsNullOrWhiteSpace(mkMoi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (mkMoi != mkNhapLai)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (var db = new QLVeMayBayEntities())
            {
                // Ở đây bạn nên lấy user đăng nhập hiện tại (ví dụ từ Session/Login)
                var user = db.NguoiDungs.FirstOrDefault();
                if (user != null && user.MatKhau == mkCu)
                {
                    user.MatKhau = mkMoi;
                    db.SaveChanges();
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Áp dụng theme
        private void BtnApDungTheme_Click(object sender, RoutedEventArgs e)
        {
            var selectedTheme = (cbTheme.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (selectedTheme == "Tối")
            {
                Application.Current.MainWindow.Background = System.Windows.Media.Brushes.DarkSlateGray;
            }
            else
            {
                Application.Current.MainWindow.Background = System.Windows.Media.Brushes.White;
            }
            MessageBox.Show($"Áp dụng theme {selectedTheme} thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
