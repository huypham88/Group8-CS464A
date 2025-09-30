using System.Linq;
using System.Windows.Controls;

namespace QuanLyVeMayBay
{
    public partial class ThongKeControl : UserControl
    {
        public ThongKeControl()
        {
            InitializeComponent();
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            using (var db = new QLVeMayBayEntities())
            {
                // Đếm khách hàng
                txtTongKhachHang.Text = db.KhachHangs.Count().ToString();

                // Đếm chuyến bay
                txtTongChuyenBay.Text = db.ChuyenBays.Count().ToString();

                // Đếm vé
                txtTongVe.Text = db.VeMayBays.Count().ToString();

                // Tổng doanh thu (nếu null thì mặc định = 0)
                var doanhThu = db.HoaDons.Sum(h => (decimal?)h.TongTien) ?? 0;
                txtTongDoanhThu.Text = doanhThu.ToString("N0") + " VNĐ";
            }
        }
    }
}
