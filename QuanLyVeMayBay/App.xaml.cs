using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace QuanLyVeMayBay
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new QLVeMayBayEntities())
            {
                // Nếu bảng NguoiDungs không có user nào thì thêm user mặc định
                if (!db.NguoiDungs.Any())
                {
                    db.NguoiDungs.Add(new NguoiDung
                    {
                        TenDangNhap = "admin",
                        MatKhau = "123", // chỉ dùng tạm để test
                        VaiTro = "Admin"
                    });
                    db.SaveChanges();
                }
            }

        }
    }
}
    
