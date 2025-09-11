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
using System.Text.RegularExpressions; // Thêm thư viện này để sử dụng Regex

namespace QL_NhaSach
{
    public partial class frmNhaXuatBan : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_nxb = new SqlDataAdapter();
        public frmNhaXuatBan()
        {
            InitializeComponent();
        }

        // Phương thức kiểm tra tên hợp lệ (chỉ cho phép chữ, số, khoảng trắng)
        private bool IsValidName(string name)
        {
            return !Regex.IsMatch(name, @"[^\p{L}\p{N}\s]");
        }

        public void LoadDataGridView_NXB()
        {
            string strSQL = "select * from NHAXB";
            ada_nxb = db.getDataAdapter(strSQL, "NHAXB");
            dtgv_nhaxuatban.DataSource = db.Dset.Tables["NHAXB"];
            DataColumn[] primarykey = new DataColumn[1];
            primarykey[0] = db.Dset.Tables["NHAXB"].Columns["MANXB"];
            db.Dset.Tables["NHAXB"].PrimaryKey = primarykey;
        }

        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_nhaxuatban.Rows.Count; i++)
                {
                    if (dtgv_nhaxuatban.Rows[i].Cells["MANXB"].Value != null && dtgv_nhaxuatban.Rows[i].Cells["MANXB"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_nhaxuatban.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_nhaxuatban.Rows[i].Selected = false;
                    }
                }
            }
        }

        public void databinding()
        {
            txt_manxb.DataBindings.Clear();
            txt_tennxb.DataBindings.Clear();

            if (dtgv_nhaxuatban.CurrentRow != null)
            {
                txt_manxb.DataBindings.Add("Text", dtgv_nhaxuatban.DataSource, "MANXB", true, DataSourceUpdateMode.Never);
                txt_tennxb.DataBindings.Add("Text", dtgv_nhaxuatban.DataSource, "TENNXB", true, DataSourceUpdateMode.Never);
            }
        }

        private void frmNhaXuatBan_Load(object sender, EventArgs e)
        {
            LoadDataGridView_NXB();
            btn_sua.Enabled = btn_luu.Enabled = btn_xoa.Enabled = false;
            txt_manxb.Enabled = txt_tennxb.Enabled = false;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            txt_manxb.Enabled = txt_tennxb.Enabled = true;
            dtgv_nhaxuatban.Enabled = false;
            txt_manxb.Clear();
            txt_tennxb.Clear();
            txt_manxb.Focus();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strmanxb = txt_manxb.Text.Trim();
            if (string.IsNullOrEmpty(strmanxb))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã nhà xuất bản để xóa!");
                txt_manxb.Focus();
                return;
            }
            try
            {
                if (db.checkExit("SACH", "MANXB", strmanxb))
                {
                    MessageBox.Show("Sách của nhà xuất bản này đang tồn tại và không thể xóa.");
                    return;
                }

                DataRow dr = db.Dset.Tables["NHAXB"].Rows.Find(strmanxb);
                if (dr == null)
                {
                    MessageBox.Show("Không tồn tại nhà xuất bản này rồi!");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có muốn xoá nhà xuất bản này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_nxb);
                    ada_nxb.Update(db.Dset, "NHAXB");
                    btn_xoa.Enabled = false;
                    txt_manxb.Enabled = txt_tennxb.Enabled = false;
                    MessageBox.Show("Xoá nhà xuất bản thành công!");
                }
                else
                {
                    MessageBox.Show("Xoá nhà xuất bản đã bị hủy!");
                }
            }
            catch
            {
                db.Dset.Tables["NHAXB"].RejectChanges(); // Đã thêm
                MessageBox.Show("Xoá thất bại!");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_tennxb.Enabled = true;
            txt_tennxb.Focus();
        }

        private void dtgv_nhaxuatban_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strmanxb = txt_manxb.Text.Trim();
            string strtennxb = txt_tennxb.Text.Trim();

            if (string.IsNullOrEmpty(strmanxb) || string.IsNullOrEmpty(strtennxb))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên nhà xuất bản!");
                if (string.IsNullOrEmpty(strmanxb))
                    txt_manxb.Focus();
                else
                    txt_tennxb.Focus();
                return;
            }

            // Thêm logic kiểm tra ký tự đặc biệt
            if (!IsValidName(strtennxb))
            {
                MessageBox.Show("Tên nhà xuất bản không được chứa ký tự đặc biệt.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tennxb.Focus();
                return;
            }

            try
            {
                if (txt_manxb.Enabled == true) // Thêm mới
                {
                    DataRow dr = db.Dset.Tables["NHAXB"].Rows.Find(strmanxb);
                    if (dr != null)
                    {
                        MessageBox.Show("Nhà xuất bản đã tồn tại!");
                        return;
                    }
                    DataRow newrow = db.Dset.Tables["NHAXB"].NewRow();
                    newrow["MANXB"] = strmanxb;
                    newrow["TENNXB"] = strtennxb;
                    db.Dset.Tables["NHAXB"].Rows.Add(newrow);
                }
                else // Chỉnh sửa
                {
                    DataRow dr = db.Dset.Tables["NHAXB"].Rows.Find(strmanxb);
                    if (dr == null)
                    {
                        MessageBox.Show("Nhà xuất bản này không tồn tại và không thể sửa.");
                        return;
                    }
                    dr["TENNXB"] = strtennxb;
                }
                SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_nxb);
                ada_nxb.Update(db.Dset, "NHAXB");
                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_manxb.Enabled = txt_tennxb.Enabled = false;
                dtgv_nhaxuatban.Enabled = true;
                MessageBox.Show("Lưu thành công");
            }
            catch
            {
                db.Dset.Tables["NHAXB"].RejectChanges();
                MessageBox.Show("Lưu thất bại");
            }
            SelectRowDefault(strmanxb);
        }

        private void dtgv_nhaxuatban_SelectionChanged(object sender, EventArgs e)
        {
            databinding();
        }

        private void txt_timnhaxuatban_TextChanged(object sender, EventArgs e)
        {
            if (db.Dset.Tables["NHAXB"] != null)
            {
                string filterText = txt_timnhaxuatban.Text.Trim();
                DataView dv = new DataView(db.Dset.Tables["NHAXB"]);
                if (string.IsNullOrEmpty(filterText))
                {
                    dtgv_nhaxuatban.DataSource = db.Dset.Tables["NHAXB"];
                }
                else
                {
                    dv.RowFilter = $"MANXB LIKE '%{filterText}%' OR TENNXB LIKE '%{filterText}%'";
                    dtgv_nhaxuatban.DataSource = dv;
                }
            }
        }
    }
}