using Microsoft.EntityFrameworkCore;
using System.Configuration; // Cần gói System.Configuration.ConfigurationManager

namespace QuanLyDiemTHPT.Data
{
    public class QLDiemContext : DbContext
    {
        // 1. Nhóm Danh Mục
        public DbSet<NamHoc> NamHocs { get; set; }
        public DbSet<HocKy> HocKys { get; set; }
        public DbSet<KhoiLop> KhoiLops { get; set; }
        public DbSet<MonHoc> MonHocs { get; set; }
        public DbSet<LoaiDiem> LoaiDiems { get; set; }

        // 2. Nhóm Con Người
        public DbSet<GiaoVien> GiaoViens { get; set; }
        public DbSet<LopHoc> LopHocs { get; set; }
        public DbSet<HocSinh> HocSinhs { get; set; }
        public DbSet<PhuHuynh> PhuHuynhs { get; set; }

        // 3. Nhóm Nghiệp Vụ & Hệ Thống
        public DbSet<PhanCong> PhanCongs { get; set; }
        public DbSet<Diem> Diems { get; set; }
        public DbSet<ThoiKhoaBieu> ThoiKhoaBieus { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<LichSuHoatDong> LichSuHoatDongs { get; set; } // Mới thêm

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Đọc chuỗi kết nối từ App.config
                string strConn = ConfigurationManager.ConnectionStrings["ChuoiKetNoiChinh"].ConnectionString;
                optionsBuilder.UseSqlServer(strConn);
            }
        }
    }
}