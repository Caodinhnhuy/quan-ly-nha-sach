using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_NhaSach
{
    public partial class frmTacGia : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_tg = new SqlDataAdapter();
        public frmTacGia()
        {
            InitializeComponent();
        }

        public void LoadDataGridView_TG()
        {
            string strSQL = "select MATG, TENTG from TACGIA";
            ada_tg = db.getDataAdapter(strSQL, "TACGIA");
            dtgv_tacgia.DataSource = db.Dset.Tables["TACGIA"];
            DataColumn[] primarykey = new DataColumn[1];
            primarykey[0] = db.Dset.Tables["TACGIA"].Columns["MATG"];
            db.Dset.Tables["TACGIA"].PrimaryKey = primarykey;
        }

        // Đây là phương thức mới được thêm vào để kiểm tra ký tự đặc biệt
        private bool IsValidName(string name)
        {
            // Regex cho phép chữ cái (tiếng Việt), số và khoảng trắng.
            // Trả về false nếu tìm thấy bất kỳ ký tự nào khác.
            return !Regex.IsMatch(name, @"[^\p{L}\p{N}\s]");
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            string tenTacGia = txt_tentg.Text.Trim();

            // Lời gọi IsValidName() đã được loại bỏ ở đây để chuyển sang nút Lưu
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            txt_matg.Enabled = txt_tentg.Enabled = true;
            dtgv_tacgia.Enabled = false;
            txt_matg.Clear();
            txt_tentg.Clear();
            txt_matg.Focus();
        }

        private void frmTacGia_Load(object sender, EventArgs e)
        {
            LoadDataGridView_TG();
            btn_sua.Enabled = btn_luu.Enabled = btn_xoa.Enabled = false;
            txt_matg.Enabled = txt_tentg.Enabled = false;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strmatg = txt_matg.Text.Trim();
            if (string.IsNullOrEmpty(strmatg))
            {
                MessageBox.Show("Vui lòng nhập mã tác giả");
                txt_matg.Focus();
                return;
            }
            try
            {
                if (db.checkExit("SACH", "MATG", strmatg))
                {
                    MessageBox.Show("Sách của tác giả này đang tồn tại");
                    return;
                }
                DataRow dr = db.Dset.Tables["TACGIA"].Rows.Find(strmatg);
                if (dr == null)
                {
                    MessageBox.Show("Không tồn tại tác giả này rồi");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có muốn xoá tác giả này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_tg);
                    ada_tg.Update(db.Dset, "TACGIA");
                    btn_xoa.Enabled = false;
                    txt_matg.Enabled = txt_tentg.Enabled = false;
                    MessageBox.Show("Xoá tác giả thành công");
                }
                else
                {
                    MessageBox.Show("Xoá tác giả đã bị hủy");
                }
            }
            catch
            {
                db.Dset.Tables["TACGIA"].RejectChanges();
                MessageBox.Show("Xoá thất bại");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_tentg.Enabled = true;
            txt_tentg.Focus();
        }

        // Đã sửa lại phương thức btn_luu_Click để thêm logic kiểm tra
        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strmatg = txt_matg.Text.Trim();
            string strtentg = txt_tentg.Text.Trim();

            // Thêm kiểm tra ở đây
            if (string.IsNullOrEmpty(strmatg))
            {
                MessageBox.Show("Vui lòng nhập mã tác giả");
                txt_matg.Focus();
                return;
            }
            if (string.IsNullOrEmpty(strtentg))
            {
                MessageBox.Show("Vui lòng nhập tên tác giả");
                txt_tentg.Focus();
                return;
            }

            // Thêm logic kiểm tra ký tự đặc biệt
            if (!IsValidName(strtentg))
            {
                MessageBox.Show("Tên tác giả không được chứa ký tự đặc biệt.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tentg.Focus();
                return;
            }

            try
            {
                if (txt_matg.Enabled == true)
                {
                    DataRow dr = db.Dset.Tables["TACGIA"].Rows.Find(strmatg);
                    if (dr != null)
                    {
                        MessageBox.Show("Đã có tác giả này rồi");
                        return;
                    }
                    DataRow newrow = db.Dset.Tables["TACGIA"].NewRow();
                    newrow["MATG"] = strmatg;
                    newrow["TENTG"] = strtentg;
                    db.Dset.Tables["TACGIA"].Rows.Add(newrow);
                }
                else
                {
                    DataRow dr = db.Dset.Tables["TACGIA"].Rows.Find(strmatg);
                    dr["TENTG"] = strtentg;
                }
                SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_tg);
                ada_tg.Update(db.Dset, "TACGIA");
                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_matg.Enabled = txt_tentg.Enabled = false;
                dtgv_tacgia.Enabled = true;
                MessageBox.Show("Lưu thành công");
            }
            catch
            {
                db.Dset.Tables["TACGIA"].RejectChanges();
                MessageBox.Show("Lưu thất bại");
            }
            SelectRowDefault(strmatg);
        }

        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_tacgia.Rows.Count; i++)
                {
                    if (dtgv_tacgia.Rows[i].Cells["MATG"].Value != null && dtgv_tacgia.Rows[i].Cells["MATG"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_tacgia.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_tacgia.Rows[i].Selected = false;
                    }
                }
            }
        }

        public void databinding()
        {
            txt_matg.DataBindings.Clear();
            txt_tentg.DataBindings.Clear();
            if (dtgv_tacgia.CurrentRow != null)
            {
                txt_matg.DataBindings.Add("Text", dtgv_tacgia.DataSource, "MATG", true, DataSourceUpdateMode.Never);
                txt_tentg.DataBindings.Add("Text", dtgv_tacgia.DataSource, "TENTG", true, DataSourceUpdateMode.Never);
            }
        }

        private void dtgv_tacgia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }

        private void dtgv_tacgia_SelectionChanged(object sender, EventArgs e)
        {
            databinding();
        }

        private void txt_timkiemtacgia_TextChanged(object sender, EventArgs e)
        {
            if (db.Dset.Tables["TACGIA"] != null)
            {
                DataView dv = new DataView(db.Dset.Tables["TACGIA"]);
                string filterText = txt_timkiemtacgia.Text.Trim();
                dv.RowFilter = $"MATG LIKE '%{filterText}%' OR TENTG LIKE '%{filterText}%'";
                dtgv_tacgia.DataSource = dv;
             
            }
        }
    }
}