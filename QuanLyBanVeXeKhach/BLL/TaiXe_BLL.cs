using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
namespace BLL
{
    public class TaiXe_BLL
    {
        TaiXe_DLA TaiXeDLA { get; set; }
        TaiXe_DTO TaiXe_DTO { get; set; }
        public TaiXe_BLL()
        {
            TaiXeDLA = new TaiXe_DLA();
            TaiXe_DTO = new TaiXe_DTO();
        }
        public List<TaiXe_DTO> get_ds_tx()
        {
            return TaiXeDLA.getdata();
        }
        public bool kt_trung(TaiXe_DTO k)
        {
            if (TaiXeDLA.KT_TrungMaTX(k.MaTX))
                return true;
            return false;
        }
        public bool insertTX(TaiXe_DTO k)
        {
            if (TaiXeDLA.InsertTX(k.MaTX, k.HoTenTX, k.SDT, k.BangLai))
                return true;
            return false;
        }
        public bool xoa_TX(TaiXe_DTO tmp)
        {
            return TaiXeDLA.Xoa_TX(tmp);
        }
        public bool sua_TX(TaiXe_DTO tmp)
        {
            return TaiXeDLA.Sua_TX(tmp);
        }
    }
}
