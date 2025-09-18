using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UlinitiTool;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_QLChuyen : Form
    {
        public frm_QLChuyen()
        {
            InitializeComponent();
        }
        DBConnect dBConnect = new DBConnect();
        DataTable dt_dulieu = new DataTable();
        public void Load_TuyenXe()
        {
            string sql = "SELECT * FROM TUYENXE";
            dt_dulieu = dBConnect.GetDataTable(sql);
            cmb_Tuyenduong.DataSource = dt_dulieu;
            cmb_Tuyenduong.DisplayMember = "TENTUYEN";
            cmb_Tuyenduong.ValueMember = "MATUYEN";
        }

        public void Load_ChuyenXe()
        {
            string sql = @"
            SELECT CX.MACH, TX.TENTUYEN, CX.MAXE, X.BIENSO, CX.NGAYKHOIHANH, CX.THOIGIANKHOIHANH, CX.THOIGIANDICHUYEN, CX.GIA,CX.MATUYEN, TXE.HOTENTX, CX.MATX
            FROM CHUYENXE CX
            JOIN TUYENXE TX ON CX.MATUYEN = TX.MATUYEN
            JOIN TAIXE TXE ON CX.MATX = TXE.MATX
            JOIN XE X ON CX.MAXE = X.MAXE";
            dt_dulieu = dBConnect.GetDataTable(sql);
            dataGridView1.DataSource = dt_dulieu;

            if (dataGridView1.Columns["MATUYEN"] != null)
                dataGridView1.Columns["MATUYEN"].Visible = false;

            if (dataGridView1.Columns["MAXE"] != null)
                dataGridView1.Columns["MAXE"].Visible = false;

            if (dataGridView1.Columns["MATX"] != null)
                dataGridView1.Columns["MATX"].Visible = false;
        }

        public void Load_Xe()
        {
            string sql = "SELECT * FROM XE";
            dt_dulieu = dBConnect.GetDataTable(sql);
            cmb_Maxe.DataSource = dt_dulieu;
            cmb_Maxe.DisplayMember = "BIENSO";
            cmb_Maxe.ValueMember = "MAXE";
        }

        public void Load_TX()
        {
            string sql = "SELECT * FROM TAIXE";
            dt_dulieu = dBConnect.GetDataTable(sql);
            cmb_TaiXe.DataSource = dt_dulieu;
            cmb_TaiXe.DisplayMember = "HOTENTX";
            cmb_TaiXe.ValueMember = "MATX";
        }
        private void frm_QLChuyen_Load(object sender, EventArgs e)
        {
           Load_TuyenXe();
           Load_ChuyenXe();
           Load_Xe();
           Load_TX();
           cmb_TaiXe.SelectedIndex = -1;
           cmb_Maxe.SelectedIndex = -1;
           cmb_Tuyenduong.SelectedIndex = -1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    txt_MaChuyen.Text = row.Cells["MACH"].Value.ToString();
                    cmb_Tuyenduong.SelectedValue = row.Cells["MATUYEN"].Value.ToString();
                    cmb_Maxe.SelectedValue = row.Cells["MAXE"].Value.ToString();
                    dtp_NgayKhoiHanh.Value = DateTime.Parse(row.Cells["NGAYKHOIHANH"].Value.ToString());
                    txt_ThoiGianKhoiHanh.Text = row.Cells["THOIGIANKHOIHANH"].Value.ToString();
                    txt_TGDiChuyen.Text = row.Cells["THOIGIANDICHUYEN"].Value.ToString();
                    cmb_TaiXe.SelectedValue = row.Cells["MATX"].Value.ToString();
                    txt_Gia.Text = row.Cells["GIA"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các TextBox và ComboBox
                int matuyen = int.Parse(cmb_Tuyenduong.SelectedValue.ToString());
                int maXe = int.Parse(cmb_Maxe.SelectedValue.ToString());
                string ngayKhoiHanh = dtp_NgayKhoiHanh.Value.ToString("yyyy-MM-dd");
                string thoiGianKhoi = txt_ThoiGianKhoiHanh.Text;
                string thoiGianDiChuyen = txt_TGDiChuyen.Text;
                int taiXe = int.Parse(cmb_TaiXe.SelectedValue.ToString());
                decimal gia = decimal.Parse(txt_Gia.Text);

                string checkSql = $@"SELECT COUNT(*) FROM CHUYENXE WHERE (MAXE = {maXe} OR MATX = {taiXe}) AND NGAYKHOIHANH = '{ngayKhoiHanh}'";
                int tmp = (int)dBConnect.getExecuteScalar(checkSql);

                if (tmp > 0)
                {
                    // Nếu xe hoặc tài xế đã tồn tại chuyến trong ngày
                    MessageBox.Show("Xe hoặc tài xế đã có chuyến đi trong ngày này. Vui lòng kiểm tra lại!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = $"INSERT INTO CHUYENXE (MATUYEN,MAXE, NGAYKHOIHANH, THOIGIANKHOIHANH, THOIGIANDICHUYEN, MATX, GIA) " +
                             $"VALUES ({matuyen},{maXe}, '{ngayKhoiHanh}', '{thoiGianKhoi}', '{thoiGianDiChuyen}',{taiXe}, {gia})";

                int result = dBConnect.getExecuteNonQuery(sql);

                if (result > 0)
                {
                    MessageBox.Show("Thêm chuyến xe thành công!");
                    Load_ChuyenXe();
                }
                else
                {
                    MessageBox.Show("Thêm chuyến xe thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                int maChuyen = int.Parse(txt_MaChuyen.Text);

                // Kiểm tra nếu chuyến xe có ghế đã được đặt
                string checkSql = $@"SELECT COUNT(*) FROM CHITIETVE WHERE MACH = {maChuyen} AND TRANGTHAIGHE = 1";

                int hasSeatsBooked = (int)dBConnect.getExecuteScalar(checkSql);

                if (hasSeatsBooked > 0)
                {
                    MessageBox.Show("Không thể xóa chuyến xe vì đã có ghế được đặt!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Nếu không có ghế nào được đặt, cho phép xóa chuyến
                string deleteSql = $@"DELETE FROM CHUYENXE WHERE MACH = {maChuyen}";
                int result = dBConnect.getExecuteNonQuery(deleteSql);

                if (result > 0)
                {
                    MessageBox.Show("Xóa chuyến xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_ChuyenXe();
                    btn_Clear_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Xóa chuyến xe thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message,"Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các TextBox và ComboBox
                int maChuyen = int.Parse(txt_MaChuyen.Text); 
                int maTuyen = int.Parse(cmb_Tuyenduong.SelectedValue.ToString()); 
                int maXe = int.Parse(cmb_Maxe.SelectedValue.ToString()); 
                string ngayKhoiHanh = dtp_NgayKhoiHanh.Value.ToString("yyyy-MM-dd");
                string thoiGianKhoi = txt_ThoiGianKhoiHanh.Text;
                string thoiGianDiChuyen = txt_TGDiChuyen.Text;
                int taiXe = int.Parse(cmb_TaiXe.SelectedValue.ToString());
                decimal gia = decimal.Parse(txt_Gia.Text);

                // Kiểm tra nếu chuyến xe có ghế đã được đặt
                string check1 = $@"SELECT COUNT(*) FROM CHITIETVE WHERE MACH = {maChuyen} AND TRANGTHAIGHE = 1";

                int hasSeatsBooked = (int)dBConnect.getExecuteScalar(check1);

                if (hasSeatsBooked > 0)
                {
                    MessageBox.Show("Không thể sửa thông tin chuyến xe vì đã có ghế được đặt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra nếu xe hoặc tài xế đã có chuyến trong ngày
                string check2 = $@"SELECT COUNT(*) FROM CHUYENXE WHERE (MAXE = {maXe} OR MATX = {taiXe}) AND NGAYKHOIHANH = '{ngayKhoiHanh}'";

                int tmp = (int)dBConnect.getExecuteScalar(check2);

                if (tmp > 0)
                {
                    // Nếu xe hoặc tài xế đã tồn tại chuyến trong ngày
                    MessageBox.Show("Xe hoặc tài xế đã có chuyến đi trong ngày này. Vui lòng kiểm tra lại!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Câu lệnh SQL cập nhật chuyến xe
                string sql = $@"UPDATE CHUYENXE
                                SET 
                                    MAXE = {maXe}, 
                                    NGAYKHOIHANH = '{ngayKhoiHanh}', 
                                    THOIGIANKHOIHANH = '{thoiGianKhoi}', 
                                    THOIGIANDICHUYEN = '{thoiGianDiChuyen}', 
                                    MATX = {taiXe},
                                    GIA = {gia},
                                    MATUYEN = {maTuyen}
                                WHERE MACH = {maChuyen}";

                int result = dBConnect.getExecuteNonQuery(sql);

                if (result > 0)
                {
                    MessageBox.Show("Cập nhật chuyến xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_ChuyenXe();
                    btn_Clear_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Cập nhật chuyến xe thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_MaChuyen.Clear();
            cmb_Tuyenduong.SelectedIndex = -1;
            cmb_Maxe.SelectedIndex = -1;
            dtp_NgayKhoiHanh.Value = DateTime.Now;
            txt_ThoiGianKhoiHanh.Clear();
            txt_TGDiChuyen.Clear();
            cmb_TaiXe.SelectedIndex = -1;
            txt_Gia.Clear();
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.ClearSelection();
            }
        }

        private void cmb_Tuyenduong_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
