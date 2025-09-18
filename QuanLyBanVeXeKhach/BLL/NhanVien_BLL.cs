using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BLL
{
    public class NhanVien_BLL
    {
        public NhanVien_DAL nvDAL { get; set; }
        public NhanVien_BLL()
        {
            nvDAL = new NhanVien_DAL();
        }
        public List<NhanVien_DTO> get_ds_nv()
        {
            return nvDAL.getdata();
        }
        public bool Them_NV(NhanVien_DTO nv)
        {
            return nvDAL.insert_NV(nv);
        }
        public bool Xoa_NV(NhanVien_DTO nv)
        {
            return nvDAL.Xoa_NV(nv);
        }
        public bool Sua_NV(NhanVien_DTO nv)
        {
            return nvDAL.Sua_NV(nv);
        }
        public string get_Chuc_Vu(string ma)
        {
            return nvDAL.Lay_Chuc_Vu(ma);
        }
        public bool Doi_MK(string mkm, string ma)
        {
            return nvDAL.Doi_MK(mkm, ma);
        }
    }
}
