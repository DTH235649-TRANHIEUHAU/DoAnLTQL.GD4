using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration; 

namespace DoAn.LTQL.Data
{
    internal class QLBHDbContext : DbContext
    {
        public DbSet<HangSanXuat> HangSanXuat { get; set; } 
        public DbSet<SanPham> SanPham { get; set; } 
        public DbSet<NhanVien> NhanVien { get; set; } 
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; } 
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; } 
        public DbSet<LoaiSanPham> LoaiSanPham { get; set; } 

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLBHConnection"].ConnectionString);
        }
    }
}
