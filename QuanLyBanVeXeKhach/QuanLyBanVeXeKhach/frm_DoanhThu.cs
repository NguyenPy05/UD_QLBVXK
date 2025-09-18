using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_DoanhThu : Form
    {
        public frm_DoanhThu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DoanhThu rpt = new DoanhThu();
            rpt.SetDatabaseLogon("sa", "123", "DESKTOP-3T788PM", "QL_BANVEXE");
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();
        }

        private void frm_DoanhThu_Load(object sender, EventArgs e)
        {
            this.crystalReportViewer1.RefreshReport();
        }
    }
}
