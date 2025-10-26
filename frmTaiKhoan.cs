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

namespace QL_NhaSach
{
    public partial class frmTaiKhoan : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_tk = new SqlDataAdapter();
        private string role;
        private string username;

        // Constructor có tham số
        public frmTaiKhoan(string role, string username)
        {
            InitializeComponent();
            this.role = role;
            this.username = username;
        }

        // Admin load tất cả
        public void LoadDataGridView_TK()
        {
            string strSQL = "SELECT * FROM TAIKHOAN";
            ada_tk = db.getDataAdapter(strSQL, "TAIKHOAN");
            dtgv_taikhoan.DataSource = db.Dset.Tables["TAIKHOAN"];
            DataColumn[] primarykey = new DataColumn[1];
            primarykey[0] = db.Dset.Tables["TAIKHOAN"].Columns["TENTAIKHOAN"];
            db.Dset.Tables["TAIKHOAN"].PrimaryKey = primarykey;
        }

        // Staff chỉ load chính mình
        private void LoadDataGridView_TK_Staff()
        {
            string strSQL = "SELECT * FROM TAIKHOAN WHERE TENTAIKHOAN = @username";
            using (SqlCommand cmd = new SqlCommand(strSQL, db.Connect))
            {
                cmd.Parameters.AddWithValue("@username", username);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dtgv_taikhoan.DataSource = dt;
            }
        }

        public void LoadCombobox_Vaitro()
        {
            cbo_vaitro.Items.Clear();
            string[] roles = { "Staff","Admin" };
            foreach (string s in roles)
            {
                cbo_vaitro.Items.Add(s);
            }
        }

        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_taikhoan.Rows.Count; i++)
                {
                    if (dtgv_taikhoan.Rows[i].Cells["TENTAIKHOAN"].Value != null &&
                        dtgv_taikhoan.Rows[i].Cells["TENTAIKHOAN"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_taikhoan.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_taikhoan.Rows[i].Selected = false;
                    }
                }
            }
        }

        public void databinding()
        {
            txt_tentk.DataBindings.Clear();
            txt_matkhau.DataBindings.Clear();
            cbo_vaitro.DataBindings.Clear();
            cbo_nhanvien.DataBindings.Clear();

            if (dtgv_taikhoan.CurrentRow != null)
            {
                txt_tentk.DataBindings.Add("Text", dtgv_taikhoan.DataSource, "TENTAIKHOAN", true, DataSourceUpdateMode.Never);
                txt_matkhau.DataBindings.Add("Text", dtgv_taikhoan.DataSource, "MATKHAU", true, DataSourceUpdateMode.Never);
                cbo_vaitro.DataBindings.Add("Text", dtgv_taikhoan.DataSource, "VAITRO", true, DataSourceUpdateMode.Never);
                cbo_nhanvien.DataBindings.Add("Text", dtgv_taikhoan.DataSource, "MANV", true, DataSourceUpdateMode.Never);
            }
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            btn_sua.Enabled = btn_luu.Enabled = btn_xoa.Enabled = false;
            txt_tentk.Enabled = txt_matkhau.Enabled = false;
            cbo_nhanvien.Enabled = cbo_vaitro.Enabled = false;

            LoadCombobox_Vaitro();
            LoadCombobox_nhanvien();

            if (role == "Admin" || role == "Manager" || role == "admin")
            {
                LoadDataGridView_TK();
            }
            else if (role == "Staff")
            {
                LoadDataGridView_TK_Staff();
                btn_them.Enabled = false;
                btn_xoa.Enabled = false;
                cbo_vaitro.Enabled = false;
                cbo_nhanvien.Enabled = false;
            }
        }

        private void LoadCombobox_nhanvien()
        {
            cbo_nhanvien.Items.Clear();
            string query = @"
            SELECT *
              FROM NhanVien nv
              WHERE NOT EXISTS (
                  SELECT 1
                  FROM TaiKhoan tk
                  WHERE tk.MaNV = nv.MaNV
              );";

            using (SqlCommand cmd = new SqlCommand(query, db.Connect))
            {
                db.openConnect();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cbo_nhanvien.Items.Add(reader["MaNV"].ToString());
                    }
                }
                db.closeConnect();
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strtaikhoan = txt_tentk.Text.Trim();
            if (string.IsNullOrEmpty(strtaikhoan))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản");
                txt_tentk.Focus();
                return;
            }
            try
            {
                DataRow dr = db.Dset.Tables["TAIKHOAN"].Rows.Find(strtaikhoan);
                if (dr == null)
                {
                    MessageBox.Show("Tài khoản này không tồn tại");
                    return;
                }

                DialogResult confirmResult = MessageBox.Show("Bạn có muốn xoá tài khoản này không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_tk);
                    ada_tk.Update(db.Dset, "TAIKHOAN");
                    btn_xoa.Enabled = false;
                    txt_tentk.Enabled = txt_matkhau.Enabled = false;
                    cbo_nhanvien.Enabled = cbo_vaitro.Enabled = false;
                    MessageBox.Show("Xóa tài khoản thành công");
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản đã bị hủy");
                }
            }
            catch
            {
                MessageBox.Show("Xóa tài khoản thất bại");
            }
        }

        private void dtgv_taikhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (role == "Admin" || role == "Manager" || role == "admin")
            {
                btn_xoa.Enabled = btn_sua.Enabled = true;
            }
            else if (role == "Staff")
            {
                btn_sua.Enabled = true;  // chỉ được sửa mật khẩu
            }
        }

        private void dtgv_taikhoan_SelectionChanged(object sender, EventArgs e)
        {
            databinding();
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            dtgv_taikhoan.Enabled = false;
            txt_tentk.Clear();
            txt_matkhau.Clear();
            cbo_vaitro.SelectedIndex = -1;
            cbo_nhanvien.SelectedIndex = -1;
            cbo_nhanvien.Text = string.Empty;
            txt_tentk.Enabled = txt_matkhau.Enabled = cbo_vaitro.Enabled = cbo_nhanvien.Enabled = true;
            txt_tentk.Focus();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;

            if (role == "Admin" || role == "Manager" || role == "admin")
            {
                txt_matkhau.Enabled = true;
                cbo_nhanvien.Enabled = cbo_vaitro.Enabled = true;
            }
            else if (role == "Staff")
            {
                txt_matkhau.Enabled = true;   // chỉ cho đổi mật khẩu
                cbo_vaitro.Enabled = false;
                cbo_nhanvien.Enabled = false;
            }

            txt_matkhau.Focus();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strtaikhoan = txt_tentk.Text.Trim();
            string strmatkhau = txt_matkhau.Text.Trim();

            if (string.IsNullOrEmpty(strtaikhoan))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản");
                txt_tentk.Focus();
                return;
            }
            if (string.IsNullOrEmpty(strmatkhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu");
                txt_matkhau.Focus();
                return;
            }

            try
            {
                if (role == "Admin" || role == "Manager" || role == "admin")
                {
                    if (txt_tentk.Enabled == true) // thêm mới
                    {
                        if (cbo_vaitro.SelectedIndex == -1)
                        {
                            MessageBox.Show("Vui lòng chọn vai trò của tài khoản");
                            cbo_vaitro.Focus();
                            return;
                        }
                        if (cbo_nhanvien.SelectedIndex == -1)
                        {
                            MessageBox.Show("Vui lòng chọn nhân viên của tài khoản");
                            cbo_nhanvien.Focus();
                            return;
                        }
                        string strvaitro = cbo_vaitro.SelectedItem.ToString();
                        string strmanv = cbo_nhanvien.SelectedItem.ToString();

                        DataRow dr = db.Dset.Tables["TAIKHOAN"].Rows.Find(strtaikhoan);
                        if (dr != null)
                        {
                            MessageBox.Show("Tài khoản này đã tồn tại");
                            return;
                        }
                        DataRow newrow = db.Dset.Tables["TAIKHOAN"].NewRow();
                        newrow["TENTAIKHOAN"] = strtaikhoan;
                        newrow["MATKHAU"] = strmatkhau;
                        newrow["VAITRO"] = strvaitro;
                        newrow["MANV"] = strmanv;
                        db.Dset.Tables["TAIKHOAN"].Rows.Add(newrow);
                    }
                    else // sửa
                    {
                        DataRow dr = db.Dset.Tables["TAIKHOAN"].Rows.Find(strtaikhoan);
                        if (dr == null)
                        {
                            MessageBox.Show("Tài khoản này không tồn tại");
                            return;
                        }

                        dr.BeginEdit();
                        dr["MATKHAU"] = txt_matkhau.Text.Trim();
                        dr["VAITRO"] = cbo_vaitro.Text.Trim();
                        dr["MANV"] = cbo_nhanvien.Text.Trim();
                        dr.EndEdit();
                    }

                }
                if (role == "Staff")
                {
                    string query = "UPDATE TAIKHOAN SET MATKHAU=@mk WHERE TENTAIKHOAN=@tk";
                    using (SqlCommand cmd = new SqlCommand(query, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@mk", strmatkhau);
                        cmd.Parameters.AddWithValue("@tk", strtaikhoan);
                        db.openConnect();
                        cmd.ExecuteNonQuery();
                        db.closeConnect();
                    }

                    // ✅ Load lại DataGridView
                    LoadDataGridView_TK_Staff();
                }
                if (role == "Admin" || role == "Manager" || role == "admin")
                {
                    SqlCommandBuilder cmdbuilder = new SqlCommandBuilder(ada_tk);
                    ada_tk.Update(db.Dset, "TAIKHOAN");
                }

                MessageBox.Show("Lưu thành công");
                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_tentk.Enabled = false;
                txt_matkhau.Enabled = false;
                cbo_nhanvien.Enabled = cbo_vaitro.Enabled = false;
                dtgv_taikhoan.Enabled = true;
                LoadCombobox_nhanvien();
                SelectRowDefault(strtaikhoan);
            }
            catch
            {
                if (role == "Admin" || role == "Manager" || role == "admin")
                {
                    db.Dset.Tables["TAIKHOAN"].RejectChanges();
                }
                MessageBox.Show("Lưu thất bại");
            }
        }

        private void cbo_vaitro_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
