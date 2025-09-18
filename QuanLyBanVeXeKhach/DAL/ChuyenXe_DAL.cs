using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ChuyenXe_DAL
    {
        string connectionString = "Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;";
        public DataTable GetChuyenXeByRoute(string diemDi, string diemDen, DateTime ngayKhoiHanh)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                CHUYENXE.MACH, 
                CHUYENXE.MATUYEN, 
                CHUYENXE.MAXE, 
                CHUYENXE.NGAYKHOIHANH, 
                CHUYENXE.THOIGIANKHOIHANH, 
                CHUYENXE.GIA, 
                (GHEXE.TONGGHE - COUNT(CHITIETVE.MACTV)) AS SoGheTrong
            FROM 
                CHUYENXE
            INNER JOIN 
                TUYENXE ON CHUYENXE.MATUYEN = TUYENXE.MATUYEN
            LEFT JOIN 
                GHEXE ON CHUYENXE.MAXE = GHEXE.MAXE
            LEFT JOIN 
                CHITIETVE ON GHEXE.MAGHEXE = CHITIETVE.MASOGHE AND CHITIETVE.MACH = CHUYENXE.MACH
            WHERE 
                TUYENXE.DIEMKHOIHANH = @DiemDi 
                AND TUYENXE.DIEMDEN = @DiemDen 
                AND CONVERT(DATE, CHUYENXE.NGAYKHOIHANH) = @NgayKhoiHanh
            GROUP BY 
                CHUYENXE.MACH, 
                CHUYENXE.MATUYEN, 
                CHUYENXE.MAXE, 
                CHUYENXE.NGAYKHOIHANH, 
                CHUYENXE.THOIGIANKHOIHANH, 
                CHUYENXE.GIA, 
                GHEXE.TONGGHE";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@DiemDi", SqlDbType.NVarChar) { Value = diemDi });
                    command.Parameters.Add(new SqlParameter("@DiemDen", SqlDbType.NVarChar) { Value = diemDen });
                    command.Parameters.Add(new SqlParameter("@NgayKhoiHanh", SqlDbType.Date) { Value = ngayKhoiHanh.Date });

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }
    }
}
