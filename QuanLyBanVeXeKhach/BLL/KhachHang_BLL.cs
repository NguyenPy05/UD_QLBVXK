using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace BLL
{
    public class KhachHang_BLL
    {
        KhachHang_DAL KhachHangDAL { get; set; }
        KhachHang_DTO KhachHang_DTO { get; set; }

        public KhachHang_BLL()
        {
            KhachHangDAL = new KhachHang_DAL();
            KhachHang_DTO = new KhachHang_DTO();
        }
        public List<KhachHang_DTO> get_ds_KH()
        {
            return KhachHangDAL.get_DanhSach_KhachHang();
        }
        public KhachHang_DTO Tim_1KH(string ma)
        {
            KhachHang_DTO tmp = new KhachHang_DTO();
            List<KhachHang_DTO> tmp_ = get_ds_KH();
            foreach (KhachHang_DTO k in tmp_)
            {
                if (ma == k.MaKH)
                {
                    tmp = k;
                    return k;
                }
            }
            return tmp;
        }
        public bool insertKH(KhachHang_DTO k)
        {
            if (KhachHangDAL.InsertKH(k.HoTenKH, k.Email, k.SDT))
                return true;
            return false;
        }
        public bool xoa_KH(KhachHang_DTO tmp)
        {
            return KhachHangDAL.Xoa_KH(tmp);
        }
        public bool sua_KH(KhachHang_DTO tmp)
        {
            return KhachHangDAL.Sua_KH(tmp);
        }
    }
}
