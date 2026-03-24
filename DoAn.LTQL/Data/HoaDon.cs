using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.LTQL.Data
{
    internal class HoaDon
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; } 
        public int KhachHangID { get; set; } 
        public DateTime NgayLap { get; set; } 
        public string? GhiChuHoaDon { get; set; } 

        // --- CÁC CỘT THÊM CHO TRẢ GÓP ---
        public bool LaTraGop { get; set; }
        public int KyHan { get; set; }
        public double LaiSuat { get; set; }
        public double TienTraTruoc { get; set; }
    }
}
