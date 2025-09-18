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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ComboBox = System.Windows.Forms.ComboBox;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_QLTuyen : Form
    {
        public frm_QLTuyen()
        {
            InitializeComponent();
        }
        DBConnect dBConnect = new DBConnect();
        DataTable dt_dulieu = new DataTable();
        private void frm_QLTuyen_Load(object sender, EventArgs e)
        {
            Load_ComboBox(cmb_DiemDi);
            Load_ComboBox(cmb_DiemDen);
            cmb_DiemDi.SelectedIndex = -1;
            cmb_DiemDen.SelectedIndex = -1;
            Load_Tuyen();
        }

        private void Load_ComboBox(ComboBox comboBox)
        {
            string sql = "SELECT * FROM DIADIEM";
            dt_dulieu = dBConnect.GetDataTable(sql);
            comboBox.DataSource = dt_dulieu;
            comboBox.DisplayMember = "TENDIADIEM";
            comboBox.ValueMember = "MADIADIEM";
        }

        public void Load_Tuyen()
        {
            string sql = "SELECT * FROM TUYENXE";
            dt_dulieu = dBConnect.GetDataTable(sql);
            dataGridView1.DataSource = dt_dulieu;
            if (dataGridView1.Columns["DIEMKHOIHANH"] != null)
                dataGridView1.Columns["DIEMKHOIHANH"].Visible = false;
            if (dataGridView1.Columns["DIEMDEN"] != null)
                dataGridView1.Columns["DIEMDEN"].Visible = false;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            try
            {
                int diemXuatPhat = int.Parse(cmb_DiemDi.SelectedValue.ToString());
                int diemDen = int.Parse(cmb_DiemDen.SelectedValue.ToString());
                string tenTuyen = $"{cmb_DiemDi.Text} - {cmb_DiemDen.Text}";

                if (diemXuatPhat == diemDen)
                {
                    MessageBox.Show("Điểm xuất phát và điểm đến không được trùng nhau!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkSql = $"SELECT COUNT(*) FROM TUYENXE WHERE DIEMKHOIHANH = {diemXuatPhat} AND DIEMDEN = {diemDen}";
                int count = (int)dBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    MessageBox.Show("Tuyến xe này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string sql = $"INSERT INTO TUYENXE (DIEMKHOIHANH, DIEMDEN, TENTUYEN) VALUES ({diemXuatPhat}, {diemDen}, N'{tenTuyen}')";
                int result = dBConnect.getExecuteNonQuery(sql);

                if (result > 0)
                {
                    MessageBox.Show("Thêm tuyến xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_Tuyen();
                }
                else
                {
                    MessageBox.Show("Thêm tuyến xe thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn tuyến xe cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maTuyen = int.Parse(dataGridView1.SelectedRows[0].Cells["MATUYEN"].Value.ToString());
                int diemXuatPhat = int.Parse(cmb_DiemDi.SelectedValue.ToString());
                int diemDen = int.Parse(cmb_DiemDen.SelectedValue.ToString());
                string tenTuyen = $"{cmb_DiemDi.Text} - {cmb_DiemDen.Text}";

                if (diemXuatPhat == diemDen)
                {
                    MessageBox.Show("Điểm xuất phát và điểm đến không được trùng nhau!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkSql = $"SELECT COUNT(*) FROM TUYENXE WHERE DIEMKHOIHANH = {diemXuatPhat} AND DIEMDEN = {diemDen}";
                int count = (int)dBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    MessageBox.Show("Tuyến xe này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string sql = $"UPDATE TUYENXE SET DIEMKHOIHANH = {diemXuatPhat}, DIEMDEN = {diemDen}, TENTUYEN = N'{tenTuyen}' WHERE MATUYEN = {maTuyen}";

                int result = dBConnect.getExecuteNonQuery(sql);

                if (result > 0)
                {
                    MessageBox.Show("Sửa thông tin tuyến xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_Tuyen();
                }
                else
                {
                    MessageBox.Show("Sửa thông tin tuyến xe thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn tuyến xe cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maTuyen = int.Parse(dataGridView1.SelectedRows[0].Cells["MATUYEN"].Value.ToString());

                DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa tuyến xe này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                    return;
                string sql = $"DELETE FROM TUYENXE WHERE MATUYEN = {maTuyen}";

                int result = dBConnect.getExecuteNonQuery(sql);

                if (result > 0)
                {
                    MessageBox.Show("Xóa tuyến xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_Tuyen();
                }
                else
                {
                    MessageBox.Show("Xóa tuyến xe thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch 
            {
                MessageBox.Show("Tuyến xe đã được chuyến xe đảm nhận không thể xóa", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            cmb_DiemDi.SelectedIndex = -1;
            cmb_DiemDen.SelectedIndex = -1;
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.ClearSelection();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    cmb_DiemDi.SelectedValue = row.Cells["DIEMKHOIHANH"].Value.ToString();
                    cmb_DiemDen.SelectedValue = row.Cells["DIEMDEN"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
