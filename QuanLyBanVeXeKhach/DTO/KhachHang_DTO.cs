using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class KhachHang_DTO
    {
        public string MaKH { get; set; }
        public string HoTenKH { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public KhachHang_DTO() { }

        public KhachHang_DTO(string maKH, string hoTenKH, string sDT, string email)
        {
            MaKH = maKH;
            HoTenKH = hoTenKH;
            SDT = sDT;
            Email = email;
        }
    }
}
