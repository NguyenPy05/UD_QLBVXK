using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using UlinitiTool;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_DatVe : Form
    {
        public frm_DatVe(string maNV)
        {
            this.maNV = maNV;
            InitializeComponent();
        }
        DBConnect dBConnect = new DBConnect();
        DataTable dt_dulieu = new DataTable();
        public ChuyenXe_BLL chuyenXeBll = new ChuyenXe_BLL();
        public string maNV;
        private void frm_DatVe_Load(object sender, EventArgs e)
        {
            LoadComboBox(cmb_DiemDi);
            LoadComboBox(cmb_DiemDen);
            cmb_DiemDi.SelectedIndex = -1;
            cmb_DiemDen.SelectedIndex = -1;
            Load_KH();
            cmb_MaKH.SelectedIndex = -1;
            cmb_MaKH.SelectedIndexChanged += cmb_MaKH_SelectedIndexChanged;
        }

        public void Load_KH()
        {
            string sql = "SELECT * FROM KHACHHANG";
            dt_dulieu = dBConnect.GetDataTable(sql);
            cmb_MaKH.DataSource = dt_dulieu;
            cmb_MaKH.ValueMember = "MAKH";
            cmb_MaKH.DisplayMember = "MAKH";
        }

        public void LoadComboBox(ComboBox comboBox)
        {
            string sql = "SELECT * FROM DIADIEM";
            dt_dulieu = dBConnect.GetDataTable(sql);
            comboBox.DataSource = dt_dulieu;
            comboBox.DisplayMember = "TENDIADIEM";
            comboBox.ValueMember = "MADIADIEM";
        }
        private void btn_TimChuyen_Click(object sender, EventArgs e)
        {
            string diemDi = cmb_DiemDi.SelectedValue?.ToString() ?? "";
            string diemDen = cmb_DiemDen.SelectedValue?.ToString() ?? "";
            DateTime ngayKhoiHanh = Date_DatVe.Value.Date;

            DataTable chuyenXeTable = chuyenXeBll.Tim_ChuyenXe(diemDi, diemDen, ngayKhoiHanh);

            if (chuyenXeTable != null && chuyenXeTable.Rows.Count > 0)
            {
                dataGridView1.DataSource = chuyenXeTable;
            }
            else
            {
                MessageBox.Show("Không tìm thấy chuyến xe phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (string.IsNullOrEmpty(cmb_MaKH.Text))
            {
                MessageBox.Show("Mã khách hàng không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int mach = (int)dataGridView1.Rows[e.RowIndex].Cells["MACH"].Value;
            int makh = (int)cmb_MaKH.SelectedValue;
            string manv = maNV;
            decimal giaVe = (decimal)dataGridView1.Rows[e.RowIndex].Cells["GIA"].Value;
            frm_ChonGhe seatForm = new frm_ChonGhe(mach,makh,giaVe,manv);
            seatForm.ShowDialog();
        }

        private void cmb_MaKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_MaKH.SelectedIndex != -1)
            {
                DataRowView selectedRow = cmb_MaKH.SelectedItem as DataRowView;

                if (selectedRow != null)
                {
                    lbl_HoTen.Text = selectedRow["HOTENKH"].ToString();
                    lbl_SDT.Text = selectedRow["SDT"].ToString();
                    lbl_Email.Text = selectedRow["EMAIL"].ToString();
                }
            }
            else
            {
                lbl_HoTen.Text="";
                lbl_SDT.Text="";
                lbl_Email.Text="";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmb_DiemDi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
