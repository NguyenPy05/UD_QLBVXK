using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanVeXeKhach
{
    public partial class XemVe : Form
    {
        private string maVe;
        public XemVe()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            // Lấy dữ liệu vé từ cơ sở dữ liệu theo MAVE
            string query = "SELECT * FROM VE WHERE MAVE = @MAVE";
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MAVE", maVe);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Kiểm tra nếu có dữ liệu
                if (dt.Rows.Count > 0)
                {
                    VeXe rpt = new VeXe();
                    rpt.SetDatabaseLogon("sa", "123", "DESKTOP-3T788PM", "QL_BANVEXE");
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.Refresh();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy vé này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void XemVe_Load(object sender, EventArgs e)
        {
            this.crystalReportViewer1.RefreshReport();
        }
    }
}
