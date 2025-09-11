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
    public partial class frmSach : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_Sach= new SqlDataAdapter();
        public frmSach()
        {
            InitializeComponent();
        }
        public void LoadDataGridView_Sach()
        {
            string strSQL = "select * from SACH";
            ada_Sach = db.getDataAdapter(strSQL, "SACH");
            dtgv_sach.DataSource = db.Dset.Tables["SACH"];
            DataColumn[] primaryKey = new DataColumn[1];
            primaryKey[0] = db.Dset.Tables["SACH"].Columns["MASACH"];
            db.Dset.Tables["SACH"].PrimaryKey = primaryKey;
        }
        public void LoadCombobox_TG()
        {
            string sql = "select * from TACGIA";
            DataTable dtb = db.getDataTable(sql, "TACGIA");
            cbo_tg.DataSource = dtb;
            cbo_tg.DisplayMember = "TENTG";
            cbo_tg.ValueMember = "MATG";
            cbo_tg.SelectedIndex = -1;
        }
        //combobox load thể loại sách
        public void LoadCombobox_TL()
        {
            string sql = "select * from THELOAI";
            DataTable dtb = db.getDataTable(sql, "THELOAI");
            cbo_tl.DataSource = dtb;
            cbo_tl.DisplayMember = "TENTL";
            cbo_tl.ValueMember = "MATL";
            cbo_tl.SelectedIndex = -1;
        }
        public void LoadCombobox_NXB()
        {
            string sql = "select * from NHAXB";
            DataTable dtb = db.getDataTable(sql, "NHAXB");
            cbo_nxb.DataSource = dtb;
            cbo_nxb.DisplayMember = "TENNXB";
            cbo_nxb.ValueMember = "MANXB";
            cbo_nxb.SelectedIndex = -1;
        }
        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_sach.Rows.Count; i++)
                {
                    if (dtgv_sach.Rows[i].Cells["MASACH"].Value != null && dtgv_sach.Rows[i].Cells["MASACH"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_sach.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_sach.Rows[i].Selected = false;
                    }
                }
            }
        }
        public void databinding(DataTable ptable)
        {
            txt_masach.DataBindings.Clear();
            txt_tensach.DataBindings.Clear();
            cbo_tg.DataBindings.Clear();
            cbo_tl.DataBindings.Clear();
            cbo_nxb.DataBindings.Clear();
            txt_giasach.DataBindings.Clear();
            txt_sl.DataBindings.Clear();


            txt_masach.DataBindings.Add(new Binding("Text", ptable, "MASACH", true, DataSourceUpdateMode.Never));
            txt_tensach.DataBindings.Add(new Binding("Text", ptable, "TENSACH", true, DataSourceUpdateMode.Never));
            cbo_tg.DataBindings.Add(new Binding("SelectedValue", ptable, "MATG", true, DataSourceUpdateMode.Never));
            cbo_tl.DataBindings.Add(new Binding("SelectedValue", ptable, "MATL", true, DataSourceUpdateMode.Never));
            cbo_nxb.DataBindings.Add(new Binding("SelectedValue", ptable, "MANXB", true, DataSourceUpdateMode.Never));
            txt_giasach.DataBindings.Add(new Binding("Text", ptable, "GIASACH", true, DataSourceUpdateMode.Never));
            txt_sl.DataBindings.Add(new Binding("Text", ptable, "SL", true, DataSourceUpdateMode.Never));
        }
        private void frmSach_Load(object sender, EventArgs e)
        {
           
            LoadDataGridView_Sach();
            LoadCombobox_NXB();
            LoadCombobox_TG();
            LoadCombobox_TL();
            txt_masach.Enabled = false;
            txt_tensach.Enabled = false;
            cbo_tg.Enabled = cbo_nxb.Enabled = cbo_tl.Enabled = false;
            txt_giasach.Enabled = txt_sl.Enabled = false;
            btn_luu.Enabled = false;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_them.Enabled = true;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            txt_masach.Enabled = true;
            txt_tensach.Enabled = true;
            cbo_tg.Enabled=cbo_nxb.Enabled=cbo_tl.Enabled=true;
            txt_giasach.Enabled=txt_sl.Enabled=true;
            dtgv_sach.Enabled = false;
            txt_masach.Clear();
            txt_tensach.Clear();
            cbo_nxb.SelectedIndex = -1;
            cbo_tg.SelectedIndex = -1;
            cbo_tl.SelectedIndex = -1;
            txt_giasach.Clear();
            txt_sl.Clear();
            txt_masach.Focus();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_tensach.Enabled = true;
            cbo_tg.Enabled = cbo_nxb.Enabled = cbo_tl.Enabled = true;
            txt_giasach.Enabled = txt_sl.Enabled = true;
            txt_tensach.Focus();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strMaSach = txt_masach.Text.Trim();

            if (string.IsNullOrEmpty(strMaSach))
            {
                MessageBox.Show("Vui lòng nhập mã sách");
                txt_masach.Focus();
                return;
            }

            try
            {
               
                DataRow dr = db.Dset.Tables["SACH"].Rows.Find(strMaSach);
                if (dr == null)
                {
                    MessageBox.Show("Không tìm thấy sách này");
                    return;
                }
                if (db.checkExit("CHITIETHD", "MASACH", strMaSach))
                {
                    MessageBox.Show("Sách này đã có trong hoá đơn!!!");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xoá sách này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_Sach);
                    ada_Sach.Update(db.Dset, "SACH");

                    btn_xoa.Enabled = false;
                    txt_masach.Enabled = false;
                    txt_tensach.Enabled = false;
                    cbo_tg.Enabled = cbo_nxb.Enabled = cbo_tl.Enabled = false;
                    txt_giasach.Enabled = txt_sl.Enabled = false;
                    MessageBox.Show("Xoá sách thành công");
                }
            }
            catch
            {
                db.Dset.Tables["SACH"].RejectChanges();
                MessageBox.Show("Xoá sách thất bại");
            }
        }

        private void txt_giasach_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
               
                e.Handled = true;
            }
        }

        private void txt_sl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
               
                e.Handled = true;
            }
        }

        private void dtgv_sach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strMaSach = txt_masach.Text.Trim();
            if (string.IsNullOrEmpty(strMaSach))
            {
                MessageBox.Show("Vui lòng nhập mã sách");
                txt_masach.Focus();
                return;
            }
            string strTenSach = txt_tensach.Text.Trim();
            if (string.IsNullOrEmpty(strTenSach))
            {
                MessageBox.Show("Vui lòng nhập tên sách");
                txt_tensach.Focus();
                return;
            }
            if (cbo_tg.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tác giả");
                cbo_tg.Focus();
                return;
            }
            string strMaTG = cbo_tg.SelectedValue.ToString();
            if (cbo_tl.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn thể loại");
                cbo_tl.Focus();
                return;
            }
            string strMaTL = cbo_tl.SelectedValue.ToString();
            if (cbo_nxb.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản");
                cbo_nxb.Focus();
                return;
            }
            string strMaNXB = cbo_nxb.SelectedValue.ToString();
            string strGiaSach = txt_giasach.Text.Trim();
            string strSL = txt_sl.Text.Trim();
            if (string.IsNullOrEmpty(strGiaSach))
            {
                MessageBox.Show("Vui lòng nhập giá sách");
                txt_giasach.Focus();
                return;
            }
            if (string.IsNullOrEmpty(strSL))
            {
                MessageBox.Show("Vui lòng nhập số lượng");
                txt_sl.Focus();
                return;
            }
            try
            {
                if (txt_masach.Enabled == true)
                {
                    DataRow dr = db.Dset.Tables["SACH"].Rows.Find(strMaSach);
                    if (dr != null)
                    {
                        MessageBox.Show("Sách đã tồn tại");
                        return;
                    }
                    DataRow newRow = db.Dset.Tables["SACH"].NewRow();
                    newRow["MASACH"] = strMaSach;
                    newRow["TENSACH"] = strTenSach;
                    newRow["MATG"] = strMaTG;
                    newRow["MATL"] = strMaTL;
                    newRow["MANXB"] = strMaNXB;
                    newRow["GIASACH"] = strGiaSach;
                    newRow["SL"] = strSL;

                    db.Dset.Tables["SACH"].Rows.Add(newRow);
                }
                else
                {
                    DataRow dr = db.Dset.Tables["SACH"].Rows.Find(strMaSach);
                    if (dr == null)
                    {
                        MessageBox.Show("Không tìm thấy sách này");
                        return;
                    }
                    dr["TENSACH"] = strTenSach;
                    dr["MATG"] = strMaTG;
                    dr["MATL"] = strMaTL;
                    dr["MANXB"] = strMaNXB;
                    dr["GIASACH"] = strGiaSach;
                    dr["SL"] = strSL;
                }

                SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_Sach);
                ada_Sach.Update(db.Dset, "SACH");

                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_masach.Enabled = false;
                txt_tensach.Enabled = false;
                cbo_tg.Enabled = cbo_nxb.Enabled = cbo_tl.Enabled = false;
                txt_giasach.Enabled = txt_sl.Enabled = false;
                dtgv_sach.Enabled = true;
                MessageBox.Show("Lưu thành công");

            }
            catch
            {
                db.Dset.Tables["SACH"].RejectChanges();
                MessageBox.Show("Lưu thất bại");
            }
            SelectRowDefault(strMaSach);
        }

        private void dtgv_sach_SelectionChanged(object sender, EventArgs e)
        {
            databinding(db.Dset.Tables["SACH"]);
        }

        private void txt_timkiemsach_TextChanged(object sender, EventArgs e)
        {
            if (db.Dset.Tables["SACH"] != null)
            {

                DataView dv = new DataView(db.Dset.Tables["SACH"]);


                dv.RowFilter = $"MASACH LIKE '%{txt_timkiemsach.Text.Trim()}%'";


                dtgv_sach.DataSource = dv;
            }
        }
    }
}
