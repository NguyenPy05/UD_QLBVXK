using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UlinitiTool
{
    public class DBConnect
    {
        SqlConnection conn;
        private string sql = "Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;";

        public SqlConnection Conn { get => conn; set => conn = value; }

        public DBConnect()
        {
            Conn = new SqlConnection(sql);
        }

        public void OpenConnect()
        {
            if (Conn.State == ConnectionState.Closed)
            {
                Conn.Open();
            }
        }
        public void CloseConnect()
        {
            if (Conn.State == ConnectionState.Open)
            {
                Conn.Close();
            }
        }

        public int getExecuteNonQuery(string sql)
        {
            OpenConnect();

            string s = sql;
            SqlCommand cmd = new SqlCommand(s, Conn);

            int kq = cmd.ExecuteNonQuery();

            CloseConnect();
            return kq;
        }

        public object getExecuteScalar(string sql)
        {
            OpenConnect();

            SqlCommand cmd = new SqlCommand(sql, Conn);

            int k = (int)cmd.ExecuteScalar();

            CloseConnect();
            return k;
        }
        public DataTable GetDataTable(string sql)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            da.Fill(dt);
            return dt;
        }

        public int getDataAdapter(string sql, DataTable dt)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(da);
            int kq = da.Update(dt);
            return kq;
        }

    }
}
