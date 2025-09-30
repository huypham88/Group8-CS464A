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
    /// Interaction logic for HoaDonControl.xaml
    /// </summary>
    public partial class HoaDonControl : UserControl
    {
        private QLVeMayBayEntities db = new QLVeMayBayEntities();
        private int selectedId = -1;

        public HoaDonControl()
        {
            InitializeComponent();
            LoadHoaDon();
            LoadVeMayBay();
        }

        private void LoadHoaDon()
        {
            dgHoaDon.ItemsSource = db.HoaDons
                                     .Select(h => new
                                     {
                                         h.Id,
                                         h.IdVe,
                                         h.NgayLap,
                                         h.TongTien
                                     })
                                     .ToList();
        }

        private void LoadVeMayBay()
        {
            cbVeMayBay.ItemsSource = db.VeMayBays.ToList();
            cbVeMayBay.DisplayMemberPath = "Id";   // có thể thay bằng SoGhe hoặc MaChuyenBay nếu bạn muốn
            cbVeMayBay.SelectedValuePath = "Id";
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var hd = new HoaDon()
                {
                    IdVe = (int)cbVeMayBay.SelectedValue,
                    NgayLap = dpNgayLap.SelectedDate ?? DateTime.Now,
                    TongTien = decimal.Parse(txtTongTien.Text)
                };

                db.HoaDons.Add(hd);
                db.SaveChanges();
                LoadHoaDon();
                MessageBox.Show("Thêm hóa đơn thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message);
            }
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!");
                return;
            }

            var hd = db.HoaDons.FirstOrDefault(x => x.Id == selectedId);
            if (hd != null)
            {
                try
                {
                    hd.IdVe = (int)cbVeMayBay.SelectedValue;
                    hd.NgayLap = dpNgayLap.SelectedDate ?? DateTime.Now;
                    hd.TongTien = decimal.Parse(txtTongTien.Text);

                    db.SaveChanges();
                    LoadHoaDon();
                    MessageBox.Show("Cập nhật thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật hóa đơn: " + ex.Message);
                }
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!");
                return;
            }

            var hd = db.HoaDons.FirstOrDefault(x => x.Id == selectedId);
            if (hd != null)
            {
                db.HoaDons.Remove(hd);
                db.SaveChanges();
                LoadHoaDon();
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            selectedId = -1;
            cbVeMayBay.SelectedIndex = -1;
            dpNgayLap.SelectedDate = null;
            txtTongTien.Text = "";
            dgHoaDon.UnselectAll();
        }

        private void dgHoaDon_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgHoaDon.SelectedItem != null)
            {
                dynamic selectedRow = dgHoaDon.SelectedItem;
                selectedId = selectedRow.Id;

                cbVeMayBay.SelectedValue = selectedRow.IdVe;
                dpNgayLap.SelectedDate = selectedRow.NgayLap;
                txtTongTien.Text = selectedRow.TongTien.ToString();
            }
        }
    }
}
