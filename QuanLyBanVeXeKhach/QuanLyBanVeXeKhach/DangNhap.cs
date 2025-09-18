using BLL;
using DTO;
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
    public partial class frm_DangNhap : Form
    {
        public frm_DangNhap()
        {
            InitializeComponent();
        }
        public delegate void MANV(string manv);
        public MANV truyenMANV;
        public delegate void TENNV(string tennv);
        public TENNV truyenTENNV;

        public delegate void MATKHAU(string mk);
        public MATKHAU truyenMATKHAU;
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        List<NhanVien_DTO> ds = new List<NhanVien_DTO>();

        public void load_NV()
        {
            ds = nvBLL.get_ds_nv();
        }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắn chắn muốn thoát khỏi ứng dụng.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frm_DangNhap_Load(object sender, EventArgs e)
        {
            load_NV();
            lbl_ThongBao.Visible = false;
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            foreach (NhanVien_DTO d in ds)
            {
                if (d.MaNV.Trim() == txt_TaiKhoan.Text.Trim() && d.Password.Trim() == txt_MatKhau.Text.Trim())
                {

                    if (truyenMANV != null)
                    {
                        truyenMANV(txt_TaiKhoan.Text);
                    }
                    if (truyenTENNV != null)
                    {
                        truyenTENNV(d.TenNV);
                    }
                    if (truyenMATKHAU != null)
                    {
                        truyenMATKHAU(txt_MatKhau.Text);
                    }
                    MessageBox.Show("Đăng Nhập Thành Công ");
                    this.Close();
                    return;
                }
            }
            lbl_ThongBao.Visible=true;
            txt_TaiKhoan.Clear();
            txt_MatKhau.Clear();
        }
    }
}
