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
    public partial class frmKhuyenMai : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_KhuyenMai = new SqlDataAdapter();
        public frmKhuyenMai()
        {
            InitializeComponent();
        }
        public void LoadDataGridView_KhuyenMai()
        {
            string strSQL = "select * from KhuyenMai";
            ada_KhuyenMai = db.getDataAdapter(strSQL, "KhuyenMai");
            dtgv_km.DataSource = db.Dset.Tables["KhuyenMai"];
            DataColumn[] primaryKey = new DataColumn[1];
            primaryKey[0] = db.Dset.Tables["KhuyenMai"].Columns["MaKM"];
            db.Dset.Tables["KhuyenMai"].PrimaryKey = primaryKey;
        }
        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_km.Rows.Count; i++)
                {
                    if (dtgv_km.Rows[i].Cells["MAKM"].Value != null && dtgv_km.Rows[i].Cells["MAKM"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_km.Rows[i].Selected = true;
                        return;
                    }
                    else
                    {
                        dtgv_km.Rows[i].Selected = false;
                    }
                }
            }
        }
        public void databinding(DataTable ptable)
        {
            txt_makm.DataBindings.Clear();
            txt_tenkm.DataBindings.Clear();
            txt_mucgiamgia.DataBindings.Clear();
            dateTimePicker_ngaykt.DataBindings.Clear();
            dateTimePicker_ngaybd.DataBindings.Clear();


            txt_makm.DataBindings.Add(new Binding("Text", ptable, "MAKM", true, DataSourceUpdateMode.Never));
            txt_tenkm.DataBindings.Add(new Binding("Text", ptable, "TENKM", true, DataSourceUpdateMode.Never));
            txt_mucgiamgia.DataBindings.Add(new Binding("Text", ptable, "PhanTramGiam", true, DataSourceUpdateMode.Never));
            dateTimePicker_ngaykt.DataBindings.Add(new Binding("Value", ptable, "NgayBatDau", true, DataSourceUpdateMode.Never));
            dateTimePicker_ngaybd.DataBindings.Add(new Binding("Value", ptable, "NgayKetThuc", true, DataSourceUpdateMode.Never));
        }
        private void dtgv_km_SelectionChanged(object sender, EventArgs e)
        {
            databinding(db.Dset.Tables["KhuyenMai"]);
        }


        private void frmKhuyenMai_Load(object sender, EventArgs e)
        {
            LoadDataGridView_KhuyenMai();
            txt_makm.Enabled = false;
            txt_tenkm.Enabled = false;
            txt_mucgiamgia.Enabled = false;
            dateTimePicker_ngaykt.Enabled = false;
            dateTimePicker_ngaybd.Enabled = false;
            btn_luu.Enabled = false;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_them.Enabled = true;
            
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            txt_makm.Clear();
            txt_tenkm.Clear();
            txt_mucgiamgia.Clear();
            txt_makm.Enabled = true;
            txt_tenkm.Enabled = true;
            txt_mucgiamgia.Enabled=true;
            dateTimePicker_ngaykt.Enabled = true;
            dateTimePicker_ngaybd.Enabled=true;
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            dtgv_km.Enabled = false;
            txt_makm.Focus();
        }

        private void dtgv_km_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_xoa.Enabled = btn_sua.Enabled = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strMAKM = txt_makm.Text.Trim();

            if (string.IsNullOrEmpty(strMAKM))
            {
                MessageBox.Show("Vui lòng nhập mã km");
                txt_makm.Focus();
                return;
            }

            try
            {

                DataRow dr = db.Dset.Tables["KhuyenMai"].Rows.Find(strMAKM);
                if (dr == null)
                {
                    MessageBox.Show("Không tìm thấy KM này");
                    return;
                }
                if (db.checkExit("HOADON", "MAKM", strMAKM))
                {
                    MessageBox.Show("Mã khuyến mãi này tồn tại trong hoá đơn!!!");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xoá mã khuyễn mãi này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_KhuyenMai);
                    ada_KhuyenMai.Update(db.Dset, "KhuyenMai");

                    btn_xoa.Enabled = false;
                    txt_makm.Enabled = false;
                    txt_tenkm.Enabled = false;
                    
                    txt_mucgiamgia.Enabled = false;
                    MessageBox.Show("Xoá thành công");
                }
            }
            catch
            {
                db.Dset.Tables["KhuyenMai"].RejectChanges();
                MessageBox.Show("Xoá thất bại");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_luu.Enabled = true;
            txt_tenkm.Enabled=true;
            txt_mucgiamgia.Enabled = true;
            dateTimePicker_ngaykt.Enabled=true;
            dateTimePicker_ngaybd .Enabled=true;
            txt_tenkm.Focus();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strmakm = txt_makm.Text.Trim();
            if (string.IsNullOrEmpty(strmakm))
            {
                MessageBox.Show("Vui lòng nhập mã km");
                txt_makm.Focus();
                return;
            }
            float phanTramGiam=float.Parse(txt_mucgiamgia.Text);
            string strTenKM = txt_tenkm.Text.Trim();
            if (string.IsNullOrEmpty(strTenKM))
            {
                MessageBox.Show("Vui lòng nhập tên km");
                txt_tenkm.Focus();
                return;
            }
            DateTime ngayKetThuc  = dateTimePicker_ngaykt.Value;
            DateTime ngayBatDau = dateTimePicker_ngaybd.Value;

            if (ngayKetThuc < ngayBatDau)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn ngày bắt đầu");
                return;
            }
            try
            {
                if (txt_makm.Enabled == true)
                {
                    DataRow dr = db.Dset.Tables["KhuyenMai"].Rows.Find(strmakm);
                    if (dr != null)
                    {
                        MessageBox.Show("Mã khuyến mãi đã tồn tại");
                        return;
                    }

                   
                    DataRow newRow = db.Dset.Tables["KhuyenMai"].NewRow();
                    newRow["MAKM"] = strmakm;
                    newRow["TENKM"] = strTenKM;
                    newRow["PHANTRAMGIAM"] = phanTramGiam;
                    newRow["NGAYBATDAU"] = ngayBatDau;
                    newRow["NGAYKETTHUC"] = ngayKetThuc;
                    
                    db.Dset.Tables["KhuyenMai"].Rows.Add(newRow);
                }
                else
                {
                    DataRow dr = db.Dset.Tables["KhuyenMai"].Rows.Find(strmakm);
                    if (dr == null)
                    {
                        MessageBox.Show("Không tìm thấy mã khuyến mãi này");
                        return;
                    }

                    dr["TENKM"] = strTenKM;
                    dr["PHANTRAMGIAM"] = phanTramGiam;
                    dr["NGAYBATDAU"] = ngayBatDau;
                    dr["NGAYKETTHUC"] = ngayKetThuc;
                }

                SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_KhuyenMai);
                ada_KhuyenMai.Update(db.Dset, "KhuyenMai");

                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_makm.Enabled = false;
                txt_tenkm.Enabled = false;
                txt_mucgiamgia.Enabled = false;
                dateTimePicker_ngaykt.Enabled = false;
                dateTimePicker_ngaybd.Enabled = false;
                dtgv_km.Enabled = true;
                LoadDataGridView_KhuyenMai();
                MessageBox.Show("Lưu thành công");

            }
            catch
            {
                db.Dset.Tables["KhuyenMai"].RejectChanges();
                MessageBox.Show("Lưu thất bại ");
            }
            SelectRowDefault(strmakm);
        }

        private void txt_mucgiamgia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txt_mucgiamgia_TextChanged(object sender, EventArgs e)
        {
            if (float.TryParse(txt_mucgiamgia.Text, out float mucgiamgia))
            {
                if (mucgiamgia < 0 || mucgiamgia > 100)
                {
                    MessageBox.Show("Mức giảm giá chỉ được phép từ 0 đến 100.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_mucgiamgia.Clear();
                    txt_mucgiamgia.Focus();
                    return;
                }
            }
            
        }

        private void dateTimePicker_ngaykt_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
