using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiXe_DTO
    {
        public string MaTX { get; set; }
        public string HoTenTX { get; set; }
        public string SDT { get; set; }
        public string BangLai { get; set; }

        public TaiXe_DTO() { }
        public TaiXe_DTO(string maTX, string hoTenTX, string sDT, string bangLai)
        {
            MaTX = maTX;
            HoTenTX = hoTenTX;
            SDT = sDT;
            BangLai = bangLai;
        }
    }

}
