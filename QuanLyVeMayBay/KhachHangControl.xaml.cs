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
    /// Interaction logic for KhachHangControl.xaml
    /// </summary>
    public partial class KhachHangControl : UserControl
    {
        private QLVeMayBayEntities db = new QLVeMayBayEntities();
        private int selectedId = -1;

        public KhachHangControl()
        {
            InitializeComponent();
            LoadKhachHang();
        }

        private void LoadKhachHang()
        {
            dgKhachHang.ItemsSource = db.KhachHangs.ToList();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var kh = new KhachHang()
            {
                HoTen = txtHoTen.Text,
                CMND = txtCMND.Text,
                DienThoai = txtDienThoai.Text,
                DiaChi = txtDiaChi.Text
            };

            db.KhachHangs.Add(kh);
            db.SaveChanges();
            LoadKhachHang();
            BtnLamMoi_Click(null, null); // reset form
            MessageBox.Show("Đã thêm khách hàng thành công!");
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            var kh = db.KhachHangs.FirstOrDefault(x => x.Id == selectedId);
            if (kh != null)
            {
                kh.HoTen = txtHoTen.Text;
                kh.CMND = txtCMND.Text;
                kh.DienThoai = txtDienThoai.Text;
                kh.DiaChi = txtDiaChi.Text;
                db.SaveChanges();
                LoadKhachHang();
                BtnLamMoi_Click(null, null); // reset form
                MessageBox.Show("Cập nhật thành công!");
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            var kh = db.KhachHangs.FirstOrDefault(x => x.Id == selectedId);
            if (kh != null)
            {
                db.KhachHangs.Remove(kh);
                db.SaveChanges();
                LoadKhachHang();
                BtnLamMoi_Click(null, null); // reset form
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            selectedId = -1;
            txtHoTen.Clear();
            txtCMND.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            dgKhachHang.UnselectAll();
            LoadKhachHang(); // làm mới lại DataGrid
        }

        private void dgKhachHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgKhachHang.SelectedItem is KhachHang kh)
            {
                selectedId = kh.Id;
                txtHoTen.Text = kh.HoTen;
                txtCMND.Text = kh.CMND;
                txtDienThoai.Text = kh.DienThoai;
                txtDiaChi.Text = kh.DiaChi;
            }
        }
    }
}
