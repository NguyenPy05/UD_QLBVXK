using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class TaiXe_DLA
    {
        string conStr = "Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;";
        SqlConnection conn;

        public TaiXe_DLA()
        {
            conn = new SqlConnection(conStr);
        }

        public List<TaiXe_DTO> getdata()
        {
            List<TaiXe_DTO> ds = new List<TaiXe_DTO>();
            string sql = "select * from TaiXe";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string ma = dr[0].ToString();
                string ten = dr[1].ToString();
                string sdt = dr[2].ToString();
                string banglai = dr[3].ToString();
                TaiXe_DTO tmp = new TaiXe_DTO(ma, ten, sdt, banglai);
                ds.Add(tmp);
            }
            conn.Close();
            return ds;
        }
        public bool KT_TrungMaTX(string ma)
        {
            string sql = "select count(*) from TaiXe where MATX='" + ma + "'";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            int kt = (int)cmd.ExecuteScalar();
            conn.Close();
            if (kt > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public bool InsertTX(string ma, string ten, string sdt, string banglai)
        {
            string sql = "insert into TaiXe values (N'" + ten + "','" + sdt + "','" + banglai + "')";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            int kt = (int)cmd.ExecuteNonQuery();
            conn.Close();
            if (kt > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Xoa_TX(TaiXe_DTO tmp)
        {
            string sqlCheckXe = "select count(*) from CHUYENXE where MATX='" + tmp.MaTX + "'";
            conn.Open();
            SqlCommand cmdCheckXe = new SqlCommand(sqlCheckXe, conn);
            int countXe = (int)cmdCheckXe.ExecuteScalar();
            conn.Close();

            if (countXe > 0)
            {
                return false;
            }
            else
            {
                string sql = "delete from TaiXe where MATX='" + tmp.MaTX + "'";
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                int kt = (int)cmd.ExecuteNonQuery();
                conn.Close();
                return kt > 0;
            }
        }
        public bool Sua_TX(TaiXe_DTO tmp)
        {
            string sql = "update TaiXe set HOTENTX=N'" + tmp.HoTenTX + "',SDT='" + tmp.SDT + "',BANGLAI='" + tmp.BangLai + "' where MATX='" + tmp.MaTX + "'";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            int kt = (int)cmd.ExecuteNonQuery();
            conn.Close();
            if (kt > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
