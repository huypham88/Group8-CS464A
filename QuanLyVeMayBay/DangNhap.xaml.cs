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
using System.Windows.Shapes;

namespace QuanLyVeMayBay
{
    /// <summary>
    /// Interaction logic for DangNhap.xaml
    /// </summary>
    public partial class DangNhap : Window
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        // Nút đăng nhập
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new QLVeMayBayEntities())
            {
                var user = db.NguoiDungs
                             .FirstOrDefault(u => u.TenDangNhap == txtUsername.Text
                                               && u.MatKhau == txtPassword.Password);
                if (user != null)
                {
                    MessageBox.Show("Đăng nhập thành công!");
                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
            }
        }

        // Nút thoát
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Checkbox hiển thị mật khẩu
        private void ShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            var pwd = txtPassword.Password;
            var parent = txtPassword.Parent as Border;

            // Tạo TextBox thay thế PasswordBox
            var txtVisible = new TextBox
            {
                Text = pwd,
                Height = 30,
                FontSize = 14,
                Padding = new Thickness(5),
                BorderThickness = new Thickness(0),
                Background = new SolidColorBrush(Color.FromRgb(250, 250, 250)),
                Name = "txtPasswordVisible"
            };

            parent.Child = txtVisible;
        }

        private void ShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            var parent = (txtPassword.Parent as Border);
            string pwd = "";

            // Lấy mật khẩu từ TextBox
            if (parent.Child is TextBox txt)
            {
                pwd = txt.Text;
            }

            // Tạo lại PasswordBox
            var pwdBox = new PasswordBox
            {
                Password = pwd,
                Height = 30,
                FontSize = 14,
                Padding = new Thickness(5),
                BorderThickness = new Thickness(0),
                Background = new SolidColorBrush(Color.FromRgb(250, 250, 250)),
                Name = "txtPassword"
            };

            parent.Child = pwdBox;
            txtPassword = pwdBox; // cập nhật reference
        }
    }
}
