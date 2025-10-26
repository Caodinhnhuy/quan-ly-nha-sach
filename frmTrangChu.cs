using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_NhaSach
{
    public partial class frmTrangChu : Form
    {
      
        private string username;
        private string role;
        private bool isLoggingOut = false;
        private string MANV;
        public frmTrangChu(string username,string role,string manv)
        {
            InitializeComponent();
            this.username = username;
            this.role = role;
            MANV = manv;
            pn_trangchu.Text = $"Đăng xuất \n({username} - {role})";
        }
        private Form currentFormChild;
        private void openChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();

            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pn_trangchu.Controls.Add(childForm);
            pn_trangchu.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void btn_dangxuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question,MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                isLoggingOut = true; 
                this.Close(); 
            }
        }
        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            Session.Role = role;
            Session.Username = username;

            if (Session.Role == "Staff")
            {
                btn_taikhoan.Enabled = true;
                btn_nhanvien.Enabled = false;  
                btn_km.Enabled = false;
            }
            else if (Session.Role == "Admin")
            {
                btn_taikhoan.Enabled = true;
                btn_nhanvien.Enabled = true;
                btn_km.Enabled = true;
            }
        }
        public static class Session
        {
            public static string Username { get; set; }
            public static string Role { get; set; }
        }

        private void btn_sach_Click(object sender, EventArgs e)
        {
            openChildForm(new frmSach());
            lbl_trangchu.Text=btn_sach.Text;
        }

        private void btn_nhacungcap_Click(object sender, EventArgs e)
        {
            openChildForm(new frmNhaXuatBan());
            lbl_trangchu.Text = btn_nhaxuatban.Text;
        }

        private void btn_theloai_Click(object sender, EventArgs e)
        {
            openChildForm(new frmTheLoai());
            lbl_trangchu.Text=btn_theloai.Text;
        }

        private void btn_tacgia_Click(object sender, EventArgs e)
        {
            openChildForm(new frmTacGia());
            lbl_trangchu.Text= btn_tacgia.Text;
        }

        private void btn_thongke_Click(object sender, EventArgs e)
        {
            openChildForm(new frmThongKe());
            lbl_trangchu.Text=btn_thongke.Text;
        }

        private void btn_nhanvien_Click(object sender, EventArgs e)
        {
            if (role == "Staff")
            {
                MessageBox.Show("Bạn chưa đủ quyền hạn để truy cập mục Nhân viên!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            openChildForm(new frmNhanVien());
            lbl_trangchu.Text = btn_nhanvien.Text;
        }

        private void btn_taikhoan_Click(object sender, EventArgs e)
        {
            openChildForm(new frmTaiKhoan(role, username));
            lbl_trangchu.Text = btn_taikhoan.Text;
        }

        private void btn_hoadon_Click(object sender, EventArgs e)
        {
            openChildForm(new frmCTHoaDon(role,MANV));
            lbl_trangchu.Text=btn_hoadon.Text;
        }

        
        private void frmTrangChu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isLoggingOut)
            {
                DialogResult r = MessageBox.Show("Bạn có muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (r == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void btn_km_Click(object sender, EventArgs e)
        {
            if (role == "Staff")
            {
                MessageBox.Show("Bạn chưa đủ quyền hạn để truy cập mục Khuyến mãi!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            openChildForm(new frmKhuyenMai());
            lbl_trangchu.Text = btn_km.Text;
        }

        private void pn_trangchu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPhieuNhap_Click(object sender, EventArgs e)
        {
            openChildForm(new frmPhieuNhap(MANV));
            lbl_trangchu.Text = btnPhieuNhap.Text;
        }

        private void btnKho_Click(object sender, EventArgs e)
        {
            openChildForm(new frmKho());
            lbl_trangchu.Text = btnKho.Text;
        }
        private void CheckSoLuongSach()
        {
            try
            {
                DBConnect db = new DBConnect();
                string sql = "SELECT MASACH, TENSACH, SL FROM SACH WHERE SL < 50";
                DataTable dt = db.getDataTable(sql, "SachCanhBao");

                if (dt != null && dt.Rows.Count > 0)
                {
                    string message = "⚠️ Các sách có số lượng dưới 50:\n\n";
                    foreach (DataRow row in dt.Rows)
                    {
                        message += $"{row["MASACH"]} - {row["TENSACH"]}: còn {row["SL"]}\n";
                    }

                    MessageBox.Show(message, "Cảnh báo kho sách",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // Đổi màu nút Kho để cảnh báo
                    btnKho.BackColor = Color.Red;
                    btnKho.ForeColor = Color.White;
                }
                else
                {
                    // Reset màu nút nếu không còn cảnh báo
                    btnKho.BackColor = SystemColors.Control;
                    btnKho.ForeColor = Color.Black;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra kho: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void frmTrangChu_Shown(object sender, EventArgs e)
        {
            CheckSoLuongSach();
        }
    }
}
