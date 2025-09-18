using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanVeXeKhach
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //using (frm_DangNhap frmDangNhap = new frm_DangNhap())
            //{
            //    if (frmDangNhap.ShowDialog() == DialogResult.OK)
            //    {
            //        Application.Run(new frmHome());
            //    }
            //}
            Application.Run(new frmHome());
        }
    }
}
