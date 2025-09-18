using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class NhanVien_DAL
    {
        string conStr = "Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;";
        SqlConnection conn;
        public NhanVien_DAL()
        {
            conn = new SqlConnection(conStr);
        }
        public List<NhanVien_DTO> getdata()
        {
            List<NhanVien_DTO> ds = new List<NhanVien_DTO>();
            string sql = "select * from NhanVien";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string ma = dr[0].ToString();
                string ten = dr[1].ToString();
                string sdt = dr[2].ToString();
                string email = dr[3].ToString();
                string ca = dr[4].ToString();
                string luong = dr[5].ToString();
                string mk = dr[6].ToString();
                string vt = dr[7].ToString();
                NhanVien_DTO tmp = new NhanVien_DTO(ma, ten, sdt, email, ca, double.Parse(luong), mk, vt);
                ds.Add(tmp);
            }
            conn.Close();
            return ds;
        }
        public bool insert_NV(NhanVien_DTO tmp)
        {
            string sql = "INSERT INTO NhanVien VALUES (N'" + tmp.TenNV + "', '" + tmp.SDT + "','" + tmp.Email + "', N'" + tmp.CaLamViec + "'," + tmp.Luong + ",'" + tmp.Password + "',N'" + tmp.VaiTro + "')";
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
        public bool Xoa_NV(NhanVien_DTO tmp)
        {
            string sql = "delete from NHANVIEN where MANV='" + tmp.MaNV + "'";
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
        public bool Sua_NV(NhanVien_DTO tmp)
        {
            string sql = "update NHANVIEN set HOTENNV=N'" + tmp.TenNV + "',SDT='" + tmp.SDT + "',EMAIL='" + tmp.Email + "',CALAMVIEC=N'" + tmp.CaLamViec + "',LUONG= " + tmp.Luong + ",MATKHAU='" + tmp.Password + "',VAITRO=N'" + tmp.VaiTro + "' where MANV='" + tmp.MaNV + "'";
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
        public string Lay_Chuc_Vu(string ma)
        {
            string mk = string.Empty;
            string sql = "select VaiTro from NHANVIEN where MANV='" + ma + "'";
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                mk = rdr[0].ToString();
            }
            conn.Close();
            return mk;
        }
        public bool Doi_MK(string mkm, string ma)
        {
            string sql = "update NHANVIEN set MATKHAU='" + mkm + "' where MANV='" + ma + "'";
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
