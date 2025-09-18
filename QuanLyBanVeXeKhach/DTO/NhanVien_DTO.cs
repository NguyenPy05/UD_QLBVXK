using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanVien_DTO
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string VaiTro { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string CaLamViec { get; set; }
        public double Luong { get; set; }
        public string Password { get; set; }

        public NhanVien_DTO(string maNV, string tenNV, string sDT, string email, string ca, double luong, string password, string vaiTro)
        {
            MaNV = maNV;
            TenNV = tenNV;
            VaiTro = vaiTro;
            SDT = sDT;
            Email = email;
            CaLamViec = ca;
            Luong = luong;
            Password = password;
        }


    }
}
