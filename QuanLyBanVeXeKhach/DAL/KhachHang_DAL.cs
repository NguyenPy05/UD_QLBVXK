using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class KhachHang_DAL
    {
        string conStr = "Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;";
        SqlConnection conn;
        public KhachHang_DAL()
        {
            conn = new SqlConnection(conStr);
        }

        public List<KhachHang_DTO> get_DanhSach_KhachHang()
        {
            List<KhachHang_DTO> ds = new List<KhachHang_DTO>();
            string sql = "select * from KhachHang";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string ma = dr[0].ToString();
                string ten = dr[1].ToString();
                string email = dr[2].ToString();
                string sdt = dr[3].ToString();

                KhachHang_DTO tmp = new KhachHang_DTO(ma, ten, email, sdt);
                ds.Add(tmp);
            }
            conn.Close();
            return ds;
        }
        public bool InsertKH(string ten, string sdt, string email)
        {
            string sql = "insert into KhachHang values (N'" + ten + "','" + sdt + "','" + email + "')";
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
        public bool Xoa_KH(KhachHang_DTO tmp)
        {
            string sql = "delete from KhachHang where MAKH='" + tmp.MaKH + "'";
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
        public bool Sua_KH(KhachHang_DTO tmp)
        {
            string sql = "update KhachHang set HOTENKH=N'" + tmp.HoTenKH + "',EMAIL='" + tmp.Email + "',SDT='" + tmp.SDT + "' where MAKH='" + tmp.MaKH + "'";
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
