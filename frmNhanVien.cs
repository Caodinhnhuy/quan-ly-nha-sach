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
    public partial class frmNhanVien : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_NV = new SqlDataAdapter();
        public frmNhanVien()
        {
            InitializeComponent();
        }

        public void LoadDataGridView_TG()
        {
            string strSQL = "select * from NHANVIEN";
            ada_NV = db.getDataAdapter(strSQL, "NHANVIEN");
            dtgv_nhanvien.DataSource = db.Dset.Tables["NHANVIEN"];
            DataColumn[] primarykey = new DataColumn[1];
            primarykey[0] = db.Dset.Tables["NHANVIEN"].Columns["MANV"];
            db.Dset.Tables["NHANVIEN"].PrimaryKey = primarykey;
        }

        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_nhanvien.Rows.Count; i++)
                {
                    if (dtgv_nhanvien.Rows[i].Cells["MANV"].Value != null && dtgv_nhanvien.Rows[i].Cells["MANV"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_nhanvien.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_nhanvien.Rows[i].Selected = false;
                    }
                }
            }
        }

        // Đã sửa lại phương thức databinding để không nhận tham số
        public void databinding()
        {
            txt_manv.DataBindings.Clear();
            txt_tennv.DataBindings.Clear();
            cbo_gt.DataBindings.Clear();
            msk_sdt.DataBindings.Clear();

            // Lấy nguồn dữ liệu hiện tại từ DataGridView, dù đó là DataTable hay DataView
            if (dtgv_nhanvien.CurrentRow != null)
            {
                txt_manv.DataBindings.Add("Text", dtgv_nhanvien.DataSource, "MANV", true, DataSourceUpdateMode.Never);
                txt_tennv.DataBindings.Add("Text", dtgv_nhanvien.DataSource, "HOTENNV", true, DataSourceUpdateMode.Never);
                cbo_gt.DataBindings.Add("Text", dtgv_nhanvien.DataSource, "GIOITINH", true, DataSourceUpdateMode.Never);
                msk_sdt.DataBindings.Add("Text", dtgv_nhanvien.DataSource, "SDT", true, DataSourceUpdateMode.Never);
            }
        }

        public void LoadCombobox_gt()
        {
            string[] role = { "Nam", "Nữ" };
            foreach (string s in role)
            {
                cbo_gt.Items.Add(s);
            }
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadDataGridView_TG();
            LoadCombobox_gt();
            btn_sua.Enabled = btn_luu.Enabled = btn_xoa.Enabled = false;
            txt_manv.Enabled = txt_tennv.Enabled = false;
            cbo_gt.Enabled = false;
            msk_sdt.Enabled = false;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            txt_manv.Enabled = txt_tennv.Enabled = true;
            cbo_gt.Enabled = true;
            msk_sdt.Enabled = true;
            dtgv_nhanvien.Enabled = false;
            txt_manv.Clear();
            txt_tennv.Clear();
            cbo_gt.SelectedIndex = -1;
            msk_sdt.Clear();
            txt_manv.Focus();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string manv = txt_manv.Text.Trim();
            if (string.IsNullOrEmpty(manv))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên.");
                txt_manv.Focus();
                return;
            }
            try
            {
                DataRow dr = db.Dset.Tables["NHANVIEN"].Rows.Find(manv);
                if (dr == null)
                {
                    MessageBox.Show("Không tồn tại nhân viên này.");
                    return;
                }
                if (db.checkExit("HOADON", "MANV", manv))
                {
                    MessageBox.Show("Nhân viên này tồn tại trong hoá đơn!!!");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có muốn xoá nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_NV);
                    ada_NV.Update(db.Dset, "NHANVIEN");
                    btn_luu.Enabled = false;
                    txt_manv.Enabled = txt_tennv.Enabled = false;
                    cbo_gt.Enabled = false;
                    msk_sdt.Enabled = false;
                    MessageBox.Show("Xoá nhân viên thành công", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Xoá nhân viên đã bị hủy");
                }
            }
            catch
            {
                db.Dset.Tables["NHANVIEN"].RejectChanges();
                MessageBox.Show("Xoá nhân viên thất bại");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_tennv.Enabled = true;
            txt_tennv.Focus();
            cbo_gt.Enabled = true;
            msk_sdt.Enabled = true;
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string manv = txt_manv.Text.Trim();
            string hoten = txt_tennv.Text.Trim();
            string gioitinh = cbo_gt.Text.Trim();
            string dthoai = msk_sdt.Text.Trim();
            List<string> DS_DSDT = new List<string>
            {
                "032", "033", "034", "035", "036", "037", "038", "039", "096", "097", "098", "086", // Viettel
                "070", "076", "077", "078", "079", "090", "093", "089", // Mobifone
                "081", "082", "083", "084", "085", "088", // Vinaphone
                "052", "056", "058", // Vietnamobile
                "099", "059", // Gmobile
            };

            if (string.IsNullOrEmpty(manv) || string.IsNullOrEmpty(hoten) || string.IsNullOrEmpty(dthoai))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.");
                return;
            }

            if (dthoai.Length < 10)
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập số điện thoại có 10 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string prefix = dthoai.Substring(0, 3);
            if (!DS_DSDT.Contains(prefix))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Đầu số không khớp với các nhà mạng tại Việt Nam.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (txt_manv.Enabled == true)
                {
                    DataRow dr = db.Dset.Tables["NHANVIEN"].Rows.Find(manv);
                    if (dr != null)
                    {
                        MessageBox.Show("Nhân viên này đã tồn tại.");
                        return;
                    }
                    DataRow newrow = db.Dset.Tables["NHANVIEN"].NewRow();
                    newrow["MANV"] = manv;
                    newrow["HOTENNV"] = hoten;
                    newrow["GIOITINH"] = gioitinh;
                    newrow["SDT"] = dthoai;
                    db.Dset.Tables["NHANVIEN"].Rows.Add(newrow);
                }
                else
                {
                    DataRow dr = db.Dset.Tables["NHANVIEN"].Rows.Find(manv);
                    dr["HOTENNV"] = hoten;
                    dr["GIOITINH"] = gioitinh;
                    dr["SDT"] = dthoai;
                }
                SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_NV);
                ada_NV.Update(db.Dset, "NHANVIEN");

                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_manv.Enabled = txt_tennv.Enabled = false;
                cbo_gt.Enabled = false;
                msk_sdt.Enabled = false;
                dtgv_nhanvien.Enabled = true;

                MessageBox.Show("Lưu nhân viên thành công");
            }
            catch
            {
                db.Dset.Tables["NHANVIEN"].RejectChanges();
                MessageBox.Show("Lưu thất bại");
            }
            SelectRowDefault(manv);
        }

        private void dtgv_nhanvien_SelectionChanged(object sender, EventArgs e)
        {
            // Gọi phương thức databinding mới
            databinding();
        }

        private void dtgv_nhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }

        private void msk_sdt_Enter(object sender, EventArgs e)
        {
            msk_sdt.SelectionStart = 0;
        }

        private void msk_sdt_Click(object sender, EventArgs e)
        {
            msk_sdt.SelectionStart = 0;
        }
    }
}