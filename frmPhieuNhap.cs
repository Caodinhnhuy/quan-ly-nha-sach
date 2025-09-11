using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QL_NhaSach
{
    public partial class frmPhieuNhap : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_PN, ada_CTPN;

        public frmPhieuNhap()
        {
            InitializeComponent();
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDataGridView_PN();
            LoadCombobox_Sach();
            ResetControl();
        }

        private void LoadDataGridView_PN()
        {
            string strSQL = "SELECT * FROM CHITIETPHIEUNHAP";
            ada_CTPN = db.getDataAdapter(strSQL, "CHITIETPHIEUNHAP");
            dtgv_ctpn.DataSource = db.Dset.Tables["CHITIETPHIEUNHAP"];

            DataColumn[] pk = new DataColumn[2];
            pk[0] = db.Dset.Tables["CHITIETPHIEUNHAP"].Columns["MAPN"];
            pk[1] = db.Dset.Tables["CHITIETPHIEUNHAP"].Columns["MASACH"];
            db.Dset.Tables["CHITIETPHIEUNHAP"].PrimaryKey = pk;
        }

        private void LoadCombobox_Sach()
        {
            string sql = "SELECT MASACH, TENSACH FROM SACH";
            DataTable dtb = db.getDataTable(sql, "SACH");

            cbo_masach.DataSource = dtb;
            cbo_masach.DisplayMember = "MASACH";   // Hiển thị mã sách
            cbo_masach.ValueMember = "MASACH";     // Giá trị thực tế cũng là mã sách
            cbo_masach.SelectedIndex = -1;

            txt_tensach.ReadOnly = true;           // Không cho nhập trực tiếp
        }

        private void ResetControl()
        {
            txt_maphieu.Enabled = false;
            txt_nhanvien.Enabled = false;
            dtp_ngaynhap.Enabled = false;
            cbo_masach.Enabled = false;
            txt_soluong.Enabled = false;
            txt_gianhap.Enabled = false;
            txt_tensach.Enabled = false;

            btn_them.Enabled = true;
            btn_luu.Enabled = false;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;

            databinding(db.Dset.Tables["CHITIETPHIEUNHAP"]);
        }

        private void databinding(DataTable ptable)
        {
            txt_maphieu.DataBindings.Clear();
            txt_nhanvien.DataBindings.Clear();
            dtp_ngaynhap.DataBindings.Clear();
            cbo_masach.DataBindings.Clear();
            txt_soluong.DataBindings.Clear();
            txt_gianhap.DataBindings.Clear();

            if (ptable == null) return;

            txt_maphieu.DataBindings.Add(new Binding("Text", ptable, "MAPN", true, DataSourceUpdateMode.Never));
            cbo_masach.DataBindings.Add(new Binding("SelectedValue", ptable, "MASACH", true, DataSourceUpdateMode.Never));
            txt_soluong.DataBindings.Add(new Binding("Text", ptable, "SOLUONG", true, DataSourceUpdateMode.Never));
            txt_gianhap.DataBindings.Add(new Binding("Text", ptable, "GIANHAP", true, DataSourceUpdateMode.Never));
        }

        // Khi chọn mã sách thì hiện ra tên sách
        private void cbo_masach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_masach.SelectedIndex >= 0)
            {
                DataRowView row = (DataRowView)cbo_masach.SelectedItem;
                txt_tensach.Text = row["TENSACH"].ToString();
            }
            else
            {
                txt_tensach.Clear();
            }
        }

        // Khi gõ tên sách → tự động chọn mã sách
        private void txt_tensach_TextChanged(object sender, EventArgs e)
        {
            string tenSach = txt_tensach.Text.Trim();
            if (string.IsNullOrEmpty(tenSach)) return;

            foreach (DataRowView item in cbo_masach.Items)
            {
                if (item["TENSACH"].ToString().StartsWith(tenSach, StringComparison.OrdinalIgnoreCase))
                {
                    cbo_masach.SelectedValue = item["MASACH"].ToString();
                    break;
                }
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;

            txt_maphieu.Enabled = true;
            txt_nhanvien.Enabled = true;
            dtp_ngaynhap.Enabled = true;
            cbo_masach.Enabled = true;
            txt_soluong.Enabled = true;
            txt_gianhap.Enabled = true;

            dtgv_ctpn.Enabled = false;

            txt_maphieu.Clear();
            txt_nhanvien.Clear();
            cbo_masach.SelectedIndex = -1;
            txt_soluong.Clear();
            txt_gianhap.Clear();
            txt_tensach.Clear();

            txt_maphieu.Focus();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_nhanvien.Enabled = true;
            dtp_ngaynhap.Enabled = true;
            cbo_masach.Enabled = true;
            txt_soluong.Enabled = true;
            txt_gianhap.Enabled = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string maPN = txt_maphieu.Text.Trim();
            string maSach = cbo_masach.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(maPN) || string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xóa");
                return;
            }

            try
            {
                DataRow dr = db.Dset.Tables["CHITIETPHIEUNHAP"].Rows.Find(new object[] { maPN, maSach });
                if (dr == null)
                {
                    MessageBox.Show("Không tìm thấy chi tiết phiếu nhập này");
                    return;
                }

                DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xoá dòng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_CTPN);
                    ada_CTPN.Update(db.Dset, "CHITIETPHIEUNHAP");

                    MessageBox.Show("Xoá thành công");
                    ResetControl();
                }
            }
            catch
            {
                db.Dset.Tables["CHITIETPHIEUNHAP"].RejectChanges();
                MessageBox.Show("Xoá thất bại");
            }
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string maPN = txt_maphieu.Text.Trim();
            string nhanvien = txt_nhanvien.Text.Trim();
            DateTime ngaynhap = dtp_ngaynhap.Value;

            if (cbo_masach.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn mã sách");
                return;
            }

            string maSach = cbo_masach.SelectedValue.ToString();
            string soluongStr = txt_soluong.Text.Trim();
            string gianhapStr = txt_gianhap.Text.Trim();

            if (string.IsNullOrEmpty(soluongStr) || string.IsNullOrEmpty(gianhapStr))
            {
                MessageBox.Show("Vui lòng nhập số lượng và giá nhập");
                return;
            }

            int soluong = int.Parse(soluongStr);
            int gianhap = int.Parse(gianhapStr);
            int thanhtien = soluong * gianhap;

            try
            {
                // Insert PHIEUNHAP nếu chưa có
                string sqlCheckPN = $"SELECT COUNT(*) FROM PHIEUNHAP WHERE MAPN='{maPN}'";
                int count = db.getCount(sqlCheckPN);
                if (count == 0)
                {
                    string sqlInsertPN = $"INSERT INTO PHIEUNHAP(MAPN, NGAYNHAP, NHANVIEN) VALUES('{maPN}', '{ngaynhap:yyyy-MM-dd}', N'{nhanvien}')";
                    db.updateDB(sqlInsertPN);
                }

                DataRow dr = db.Dset.Tables["CHITIETPHIEUNHAP"].Rows.Find(new object[] { maPN, maSach });
                if (dr != null)
                {
                    dr["SOLUONG"] = soluong;
                    dr["GIANHAP"] = gianhap;
                    dr["THANHTIEN"] = thanhtien;
                }
                else
                {
                    DataRow newRow = db.Dset.Tables["CHITIETPHIEUNHAP"].NewRow();
                    newRow["MAPN"] = maPN;
                    newRow["MASACH"] = maSach;
                    newRow["SOLUONG"] = soluong;
                    newRow["GIANHAP"] = gianhap;
                    newRow["THANHTIEN"] = thanhtien;
                    db.Dset.Tables["CHITIETPHIEUNHAP"].Rows.Add(newRow);
                }

                SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_CTPN);
                ada_CTPN.Update(db.Dset, "CHITIETPHIEUNHAP");

                MessageBox.Show("Lưu thành công");
                dtgv_ctpn.Enabled = true;
                ResetControl();
            }
            catch (Exception ex)
            {
                db.Dset.Tables["CHITIETPHIEUNHAP"].RejectChanges();
                MessageBox.Show("Lưu thất bại: " + ex.Message);
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
            private void dtgv_ctpn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }
    }
}
