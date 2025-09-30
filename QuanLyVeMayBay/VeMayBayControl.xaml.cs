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
    /// Interaction logic for VeMayBayControl.xaml
    /// </summary>
    public partial class VeMayBayControl : UserControl
    {
        private QLVeMayBayEntities db = new QLVeMayBayEntities();

        public VeMayBayControl()
        {
            InitializeComponent();
            LoadChuyenBay();
            LoadKhachHang();
            LoadVeMayBay();
        }

        private void LoadChuyenBay()
        {
            var listChuyenBay = db.ChuyenBays.ToList();
            cbChuyenBay.ItemsSource = listChuyenBay;
            cbChuyenBay.DisplayMemberPath = "MaChuyenBay";   // Hiển thị mã chuyến bay
            cbChuyenBay.SelectedValuePath = "Id";            // Giá trị thực
        }

        private void LoadKhachHang()
        {
            var listKhachHang = db.KhachHangs.ToList();
            cbKhachHang.ItemsSource = listKhachHang;
            cbKhachHang.DisplayMemberPath = "HoTen"; // Hiển thị họ tên khách
            cbKhachHang.SelectedValuePath = "Id";
        }

        private void LoadVeMayBay()
        {
            var listVe = db.VeMayBays
                .Select(v => new
                {
                    v.Id,
                    MaChuyenBay = v.ChuyenBay.MaChuyenBay,
                    KhachHang = v.KhachHang.HoTen,
                    v.SoGhe,

                })
                .ToList();

            dgVeMayBay.ItemsSource = listVe;
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (cbChuyenBay.SelectedValue == null || cbKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến bay và khách hàng.");
                return;
            }

            VeMayBay ve = new VeMayBay
            {
                IdChuyenBay = (int)cbChuyenBay.SelectedValue,
                IdKhachHang = (int)cbKhachHang.SelectedValue,
                SoGhe = txtSoGhe.Text,

            };

            db.VeMayBays.Add(ve);
            db.SaveChanges();
            LoadVeMayBay();
            MessageBox.Show("Thêm vé thành công!");
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (dgVeMayBay.SelectedItem == null) return;

            int id = (int)((dynamic)dgVeMayBay.SelectedItem).Id;
            var ve = db.VeMayBays.Find(id);
            if (ve != null)
            {
                ve.IdChuyenBay = (int)cbChuyenBay.SelectedValue;
                ve.IdKhachHang = (int)cbKhachHang.SelectedValue;
                ve.SoGhe = txtSoGhe.Text;


                db.SaveChanges();
                LoadVeMayBay();
                MessageBox.Show("Cập nhật thành công!");
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (dgVeMayBay.SelectedItem == null) return;

            int id = (int)((dynamic)dgVeMayBay.SelectedItem).Id;
            var ve = db.VeMayBays.Find(id);
            if (ve != null)
            {
                db.VeMayBays.Remove(ve);
                db.SaveChanges();
                LoadVeMayBay();
                MessageBox.Show("Xóa vé thành công!");
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            txtSoGhe.Clear();
            txtGiaVe.Clear();
            cbChuyenBay.SelectedIndex = -1;
            cbKhachHang.SelectedIndex = -1;
        }
    }
}
