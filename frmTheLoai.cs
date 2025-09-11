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
using System.Text.RegularExpressions;

namespace QL_NhaSach
{
    public partial class frmTheLoai : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_tl = new SqlDataAdapter();
        public frmTheLoai()
        {
            InitializeComponent();
        }

        // Phương thức kiểm tra tên hợp lệ
        private bool IsValidName(string name)
        {
            // Biểu thức chính quy cho phép chữ cái (tiếng Việt), số và khoảng trắng
            return !Regex.IsMatch(name, @"[^\p{L}\p{N}\s]");
        }

        public void LoadDataGridView_TL()
        {
            string strSQL = "select MATL, TENTL from THELOAI";
            ada_tl = db.getDataAdapter(strSQL, "THELOAI");
            dtgv_theloai.DataSource = db.Dset.Tables["THELOAI"];
            DataColumn[] primaryKey = new DataColumn[1];
            primaryKey[0] = db.Dset.Tables["THELOAI"].Columns["MATL"];
            db.Dset.Tables["THELOAI"].PrimaryKey = primaryKey;
        }

        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_theloai.Rows.Count; i++)
                {
                    if (dtgv_theloai.Rows[i].Cells["MATL"].Value != null && dtgv_theloai.Rows[i].Cells["MATL"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_theloai.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_theloai.Rows[i].Selected = false;
                    }
                }
            }
        }

        public void databinding()
        {
            txt_matl.DataBindings.Clear();
            txt_tentl.DataBindings.Clear();
            if (dtgv_theloai.CurrentRow != null)
            {
                txt_matl.DataBindings.Add("Text", dtgv_theloai.DataSource, "MATL", true, DataSourceUpdateMode.Never);
                txt_tentl.DataBindings.Add("Text", dtgv_theloai.DataSource, "TENTL", true, DataSourceUpdateMode.Never);
            }
        }

        private void frmTheLoai_Load(object sender, EventArgs e)
        {
            LoadDataGridView_TL();
            btn_sua.Enabled = btn_luu.Enabled = btn_xoa.Enabled = false;
            txt_matl.Enabled = txt_tentl.Enabled = false;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            btn_xoa.Enabled = false;
            btn_sua.Enabled = false;
            txt_matl.Enabled = true;
            txt_tentl.Enabled = true;
            dtgv_theloai.Enabled = false;
            txt_matl.Clear();
            txt_tentl.Clear();
            txt_matl.Focus();
        }

        private void dtgv_theloai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strmatl = txt_matl.Text.Trim();
            if (string.IsNullOrEmpty(strmatl))
            {
                MessageBox.Show("Vui lòng nhập mã thể loại!!");
                txt_matl.Focus();
                return;
            }
            try
            {
                if (db.checkExit("SACH", "MATL", strmatl))
                {
                    MessageBox.Show("Sách của thể loại này đang tồn tại");
                    return;
                }
                DataRow dr = db.Dset.Tables["THELOAI"].Rows.Find(strmatl);
                if (dr == null)
                {
                    MessageBox.Show("Không tồn tại thể loại này rồi");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có muốn xoá thể loại này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_tl);
                    ada_tl.Update(db.Dset, "THELOAI");
                    btn_xoa.Enabled = false;
                    txt_matl.Enabled = txt_tentl.Enabled = false;
                    MessageBox.Show("Xoá thể loại thành công");
                }
                else
                {
                    MessageBox.Show("Xoá thể loại đã bị hủy");
                }
            }
            catch
            {
                db.Dset.Tables["THELOAI"].RejectChanges();
                MessageBox.Show("Xoá thất bại");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_tentl.Enabled = true;
            txt_tentl.Focus();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strmatl = txt_matl.Text.Trim();
            string strtentl = txt_tentl.Text.Trim();

            // Thêm kiểm tra ở đây
            if (string.IsNullOrEmpty(strmatl) || string.IsNullOrEmpty(strtentl))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên thể loại");
                if (string.IsNullOrEmpty(strmatl))
                    txt_matl.Focus();
                else
                    txt_tentl.Focus();
                return;
            }

            // Thêm logic kiểm tra ký tự đặc biệt
            if (!IsValidName(strtentl))
            {
                MessageBox.Show("Tên thể loại không được chứa ký tự đặc biệt.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tentl.Focus();
                return;
            }

            try
            {
                if (txt_matl.Enabled == true) // Kiểm tra nếu thêm mới
                {
                    DataRow dr = db.Dset.Tables["THELOAI"].Rows.Find(strmatl);
                    if (dr != null)
                    {
                        MessageBox.Show("Đã có thể loại này rồi");
                        return;
                    }
                    DataRow newrow = db.Dset.Tables["THELOAI"].NewRow();
                    newrow["MATL"] = strmatl;
                    newrow["TENTL"] = strtentl;
                    db.Dset.Tables["THELOAI"].Rows.Add(newrow);
                }
                else // Nếu sửa
                {
                    DataRow dr = db.Dset.Tables["THELOAI"].Rows.Find(strmatl);
                    dr["TENTL"] = strtentl;
                }
                SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_tl);
                ada_tl.Update(db.Dset, "THELOAI");
                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_matl.Enabled = txt_tentl.Enabled = false;
                dtgv_theloai.Enabled = true;
                MessageBox.Show("Lưu thành công");
            }
            catch
            {
                db.Dset.Tables["THELOAI"].RejectChanges();
                MessageBox.Show("Lưu thất bại");
            }
            SelectRowDefault(strmatl);
        }

        private void dtgv_theloai_SelectionChanged(object sender, EventArgs e)
        {
            databinding();
        }

        private void txt_timtheloai_TextChanged(object sender, EventArgs e)
        {
            if (db.Dset.Tables["THELOAI"] != null)
            {
                string filterText = txt_timtheloai.Text.Trim();
                DataView dv = new DataView(db.Dset.Tables["THELOAI"]);
                if (string.IsNullOrEmpty(filterText))
                {
                    dtgv_theloai.DataSource = db.Dset.Tables["THELOAI"];
                }
                else
                {
                    dv.RowFilter = $"MATL LIKE '%{filterText}%' OR TENTL LIKE '%{filterText}%'";
                    dtgv_theloai.DataSource = dv;
                }
            }
        }

        private void txt_tentl_TextChanged(object sender, EventArgs e)
        {

        }
    }
}