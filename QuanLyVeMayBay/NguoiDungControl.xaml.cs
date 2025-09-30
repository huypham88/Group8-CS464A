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
    /// Interaction logic for NguoiDungControl.xaml
    /// </summary>
    public partial class NguoiDungControl : UserControl
    {
        private QLVeMayBayEntities db = new QLVeMayBayEntities();
        private int selectedId = -1;

        public NguoiDungControl()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgNguoiDung.ItemsSource = db.NguoiDungs.ToList();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var nd = new NguoiDung()
            {
                TenDangNhap = txtTenDangNhap.Text,
                MatKhau = txtMatKhau.Password,
                VaiTro = (cbVaiTro.SelectedItem as ComboBoxItem)?.Content.ToString()
            };

            db.NguoiDungs.Add(nd);
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Đã thêm người dùng thành công!");
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn người dùng cần sửa!");
                return;
            }

            var nd = db.NguoiDungs.FirstOrDefault(x => x.Id == selectedId);
            if (nd != null)
            {
                nd.TenDangNhap = txtTenDangNhap.Text;
                nd.MatKhau = txtMatKhau.Password;
                nd.VaiTro = (cbVaiTro.SelectedItem as ComboBoxItem)?.Content.ToString();

                db.SaveChanges();
                LoadData();
                MessageBox.Show("Cập nhật thành công!");
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn người dùng cần xóa!");
                return;
            }

            var nd = db.NguoiDungs.FirstOrDefault(x => x.Id == selectedId);
            if (nd != null)
            {
                db.NguoiDungs.Remove(nd);
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            selectedId = -1;
            txtTenDangNhap.Text = "";
            txtMatKhau.Password = "";
            cbVaiTro.SelectedIndex = -1;
            dgNguoiDung.UnselectAll();
        }

        private void dgNguoiDung_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgNguoiDung.SelectedItem is NguoiDung nd)
            {
                selectedId = nd.Id;
                txtTenDangNhap.Text = nd.TenDangNhap;
                txtMatKhau.Password = nd.MatKhau;
                cbVaiTro.SelectedItem = cbVaiTro.Items.Cast<ComboBoxItem>().FirstOrDefault(i => i.Content.ToString() == nd.VaiTro);
            }
        }
    }
}

