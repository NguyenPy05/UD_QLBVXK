using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class ChuyenXe_BLL
    {
        private ChuyenXe_DAL chuyenXeDal = new ChuyenXe_DAL();

        public DataTable Tim_ChuyenXe(string diemDi, string diemDen, DateTime ngayKhoiHanh)
        {
            return chuyenXeDal.GetChuyenXeByRoute(diemDi, diemDen, ngayKhoiHanh);
        }
    }
}
