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
    /// Interaction logic for ChuyenBayControl.xaml
    /// </summary>
    public partial class ChuyenBayControl : UserControl
    {
        private QLVeMayBayEntities db = new QLVeMayBayEntities();

        public ChuyenBayControl()
        {
            InitializeComponent();
            LoadChuyenBay();
        }

        private void LoadChuyenBay()
        {
            dgChuyenBay.ItemsSource = db.ChuyenBays.ToList();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var cb = new ChuyenBay()
                {
                    MaChuyenBay = txtMaChuyenBay.Text,
                    NoiDi = txtNoiDi.Text,
                    NoiDen = txtNoiDen.Text,
                    NgayBay = dpNgayBay.SelectedDate ?? DateTime.Now,
                    Gia = decimal.Parse(txtGia.Text)
                };

                db.ChuyenBays.Add(cb);
                db.SaveChanges();
                LoadChuyenBay();
                MessageBox.Show("Thêm chuyến bay thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (dgChuyenBay.SelectedItem is ChuyenBay cb)
            {
                cb.MaChuyenBay = txtMaChuyenBay.Text;
                cb.NoiDi = txtNoiDi.Text;
                cb.NoiDen = txtNoiDen.Text;
                cb.NgayBay = dpNgayBay.SelectedDate ?? DateTime.Now;
                cb.Gia = decimal.Parse(txtGia.Text);

                db.SaveChanges();
                LoadChuyenBay();
                MessageBox.Show("Sửa thành công!");
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (dgChuyenBay.SelectedItem is ChuyenBay cb)
            {
                db.ChuyenBays.Remove(cb);
                db.SaveChanges();
                LoadChuyenBay();
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            txtMaChuyenBay.Clear();
            txtNoiDi.Clear();
            txtNoiDen.Clear();
            txtGia.Clear();
            dpNgayBay.SelectedDate = null;
            LoadChuyenBay();
        }

        private void dgChuyenBay_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgChuyenBay.SelectedItem is ChuyenBay cb)
            {
                txtMaChuyenBay.Text = cb.MaChuyenBay;
                txtNoiDi.Text = cb.NoiDi;
                txtNoiDen.Text = cb.NoiDen;
                dpNgayBay.SelectedDate = cb.NgayBay;
                txtGia.Text = cb.Gia.ToString();
            }
        }
    }
}

