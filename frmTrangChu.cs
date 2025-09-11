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
            if(role== "Staff")
            {
                btn_nhanvien.Enabled = false;
                btn_taikhoan.Enabled = false;
                btn_km.Enabled=false;
            }
            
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
            openChildForm(new frmNhanVien());
            lbl_trangchu.Text=btn_nhanvien.Text;
        }

        private void btn_taikhoan_Click(object sender, EventArgs e)
        {
            openChildForm(new frmTaiKhoan());
            lbl_trangchu.Text=btn_taikhoan.Text;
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
            openChildForm(new frmKhuyenMai());  
            lbl_trangchu.Text = btn_km.Text;
        }

        private void pn_trangchu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPhieuNhap_Click(object sender, EventArgs e)
        {
            openChildForm(new frmPhieuNhap());
            lbl_trangchu.Text = btnPhieuNhap.Text;
        }

        private void btnKho_Click(object sender, EventArgs e)
        {
            openChildForm(new frmKho());
            lbl_trangchu.Text = btnKho.Text;
        }
    }
}
