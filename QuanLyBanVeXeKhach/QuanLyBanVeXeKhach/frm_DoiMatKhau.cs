using BLL;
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
    public partial class frm_DoiMatKhau : Form
    {
        public string MKC { get; set; }
        public string MaNV { get; set; }
        public frm_DoiMatKhau(string MatKhauCu, string maNV)
        {
            MKC = MatKhauCu;
            MaNV = maNV;
            InitializeComponent();
        }

        private void frm_DoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void btn_DoiMatKhau_Click(object sender, EventArgs e)
        {
            NhanVien_BLL nvBLL = new NhanVien_BLL();
            if (txtMKC.Text == MKC && txtMKM1.Text == txtMKM2.Text)
            {
                if (nvBLL.Doi_MK(txtMKM1.Text, MaNV))
                {
                    MessageBox.Show("Đổi MẬt Khẩu Thành Công");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đổi MẬt Khẩu Thất Bại");
                }
            }
            else
            {
                MessageBox.Show("Sai Mật Khẩu");
            }
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
