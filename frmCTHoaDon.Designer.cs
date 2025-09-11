namespace QL_NhaSach
{
    partial class frmCTHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txt_TenKhachHang = new System.Windows.Forms.TextBox();
            this.lbl_TenKhachHang = new System.Windows.Forms.Label();
            this.lstv_ChonSach = new System.Windows.Forms.ListView();
            this.nud_sl = new System.Windows.Forms.NumericUpDown();
            this.lbl_SoLuong = new System.Windows.Forms.Label();
            this.btn_ChonSach = new System.Windows.Forms.Button();
            this.dateTimePicker_NgayLap = new System.Windows.Forms.DateTimePicker();
            this.lbl_NgayLap = new System.Windows.Forms.Label();
            this.txt_TenKH = new System.Windows.Forms.TextBox();
            this.lbl_TenKH = new System.Windows.Forms.Label();
            this.lstv_ChiTietHoaDon = new System.Windows.Forms.ListView();
            this.btn_CTHD = new System.Windows.Forms.Button();
            this.lstv_hoadon = new System.Windows.Forms.ListView();
            this.btn_XoaHD = new System.Windows.Forms.Button();
            this.btn_ThemHD = new System.Windows.Forms.Button();
            this.lbl_nv = new System.Windows.Forms.Label();
            this.btn_xuathd = new System.Windows.Forms.Button();
            this.pn_HD = new System.Windows.Forms.Panel();
            this.btn_addmakm = new System.Windows.Forms.Button();
            this.cbo_makm = new System.Windows.Forms.ComboBox();
            this.lbl_makm = new System.Windows.Forms.Label();
            this.pn_KH = new System.Windows.Forms.Panel();
            this.txt_tienkhtra = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pn_XoaThem = new System.Windows.Forms.Panel();
            this.gb_ThemHD = new System.Windows.Forms.GroupBox();
            this.txt_nhanvien = new System.Windows.Forms.TextBox();
            this.lbl_mahd = new System.Windows.Forms.Label();
            this.txt_MaHD = new System.Windows.Forms.TextBox();
            this.pn_ChonSach = new System.Windows.Forms.Panel();
            this.txt_timkiemmasach = new System.Windows.Forms.TextBox();
            this.lbl_timkiemms = new System.Windows.Forms.Label();
            this.lblChonSach = new System.Windows.Forms.Label();
            this.btn_SuaSL = new System.Windows.Forms.Button();
            this.btn_XoaSach = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nud_sl)).BeginInit();
            this.pn_HD.SuspendLayout();
            this.pn_KH.SuspendLayout();
            this.pn_XoaThem.SuspendLayout();
            this.gb_ThemHD.SuspendLayout();
            this.pn_ChonSach.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_TenKhachHang
            // 
            this.txt_TenKhachHang.BackColor = System.Drawing.Color.Chartreuse;
            this.txt_TenKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_TenKhachHang.Font = new System.Drawing.Font("Tahoma", 10.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txt_TenKhachHang.Location = new System.Drawing.Point(201, 7);
            this.txt_TenKhachHang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenKhachHang.Name = "txt_TenKhachHang";
            this.txt_TenKhachHang.ReadOnly = true;
            this.txt_TenKhachHang.Size = new System.Drawing.Size(333, 21);
            this.txt_TenKhachHang.TabIndex = 67;
            this.txt_TenKhachHang.TextChanged += new System.EventHandler(this.txt_TenKhachHang_TextChanged);
            // 
            // lbl_TenKhachHang
            // 
            this.lbl_TenKhachHang.AutoSize = true;
            this.lbl_TenKhachHang.Font = new System.Drawing.Font("Tahoma", 10.25F, System.Drawing.FontStyle.Bold);
            this.lbl_TenKhachHang.Location = new System.Drawing.Point(4, 7);
            this.lbl_TenKhachHang.Name = "lbl_TenKhachHang";
            this.lbl_TenKhachHang.Size = new System.Drawing.Size(181, 22);
            this.lbl_TenKhachHang.TabIndex = 66;
            this.lbl_TenKhachHang.Text = "TÊN KHÁCH HÀNG:";
            // 
            // lstv_ChonSach
            // 
            this.lstv_ChonSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lstv_ChonSach.HideSelection = false;
            this.lstv_ChonSach.Location = new System.Drawing.Point(47, 82);
            this.lstv_ChonSach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstv_ChonSach.Name = "lstv_ChonSach";
            this.lstv_ChonSach.Size = new System.Drawing.Size(719, 267);
            this.lstv_ChonSach.TabIndex = 63;
            this.lstv_ChonSach.UseCompatibleStateImageBehavior = false;
            // 
            // nud_sl
            // 
            this.nud_sl.Location = new System.Drawing.Point(165, 382);
            this.nud_sl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_sl.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nud_sl.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_sl.Name = "nud_sl";
            this.nud_sl.Size = new System.Drawing.Size(168, 22);
            this.nud_sl.TabIndex = 41;
            this.nud_sl.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lbl_SoLuong
            // 
            this.lbl_SoLuong.AutoSize = true;
            this.lbl_SoLuong.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_SoLuong.Location = new System.Drawing.Point(54, 384);
            this.lbl_SoLuong.Name = "lbl_SoLuong";
            this.lbl_SoLuong.Size = new System.Drawing.Size(105, 22);
            this.lbl_SoLuong.TabIndex = 2;
            this.lbl_SoLuong.Text = "SỐ LƯỢNG:";
            // 
            // btn_ChonSach
            // 
            this.btn_ChonSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_ChonSach.Location = new System.Drawing.Point(345, 372);
            this.btn_ChonSach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ChonSach.Name = "btn_ChonSach";
            this.btn_ChonSach.Size = new System.Drawing.Size(112, 41);
            this.btn_ChonSach.TabIndex = 40;
            this.btn_ChonSach.Text = "CHỌN SÁCH";
            this.btn_ChonSach.UseVisualStyleBackColor = true;
            this.btn_ChonSach.Click += new System.EventHandler(this.btn_ChonSach_Click);
            // 
            // dateTimePicker_NgayLap
            // 
            this.dateTimePicker_NgayLap.Enabled = false;
            this.dateTimePicker_NgayLap.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.dateTimePicker_NgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker_NgayLap.Location = new System.Drawing.Point(228, 180);
            this.dateTimePicker_NgayLap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker_NgayLap.Name = "dateTimePicker_NgayLap";
            this.dateTimePicker_NgayLap.Size = new System.Drawing.Size(336, 28);
            this.dateTimePicker_NgayLap.TabIndex = 9;
            // 
            // lbl_NgayLap
            // 
            this.lbl_NgayLap.AutoSize = true;
            this.lbl_NgayLap.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_NgayLap.Location = new System.Drawing.Point(29, 180);
            this.lbl_NgayLap.Name = "lbl_NgayLap";
            this.lbl_NgayLap.Size = new System.Drawing.Size(113, 22);
            this.lbl_NgayLap.TabIndex = 0;
            this.lbl_NgayLap.Text = "* NGÀY LẬP:";
            // 
            // txt_TenKH
            // 
            this.txt_TenKH.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.txt_TenKH.Location = new System.Drawing.Point(228, 75);
            this.txt_TenKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenKH.Name = "txt_TenKH";
            this.txt_TenKH.Size = new System.Drawing.Size(337, 32);
            this.txt_TenKH.TabIndex = 1;
            this.txt_TenKH.TextChanged += new System.EventHandler(this.txt_TenKH_TextChanged);
            // 
            // lbl_TenKH
            // 
            this.lbl_TenKH.AutoSize = true;
            this.lbl_TenKH.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_TenKH.Location = new System.Drawing.Point(29, 84);
            this.lbl_TenKH.Name = "lbl_TenKH";
            this.lbl_TenKH.Size = new System.Drawing.Size(181, 22);
            this.lbl_TenKH.TabIndex = 0;
            this.lbl_TenKH.Text = "* TÊN KHÁCH HÀNG:";
            // 
            // lstv_ChiTietHoaDon
            // 
            this.lstv_ChiTietHoaDon.BackColor = System.Drawing.SystemColors.Info;
            this.lstv_ChiTietHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lstv_ChiTietHoaDon.HideSelection = false;
            this.lstv_ChiTietHoaDon.Location = new System.Drawing.Point(3, 33);
            this.lstv_ChiTietHoaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstv_ChiTietHoaDon.Name = "lstv_ChiTietHoaDon";
            this.lstv_ChiTietHoaDon.Size = new System.Drawing.Size(896, 169);
            this.lstv_ChiTietHoaDon.TabIndex = 58;
            this.lstv_ChiTietHoaDon.UseCompatibleStateImageBehavior = false;
            this.lstv_ChiTietHoaDon.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lstv_ChiTietHoaDon_ItemChecked);
            this.lstv_ChiTietHoaDon.SelectedIndexChanged += new System.EventHandler(this.lstv_ChiTietHoaDon_SelectedIndexChanged);
            // 
            // btn_CTHD
            // 
            this.btn_CTHD.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_CTHD.Font = new System.Drawing.Font("Tahoma", 10.25F, System.Drawing.FontStyle.Bold);
            this.btn_CTHD.Location = new System.Drawing.Point(440, 246);
            this.btn_CTHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_CTHD.Name = "btn_CTHD";
            this.btn_CTHD.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_CTHD.Size = new System.Drawing.Size(232, 42);
            this.btn_CTHD.TabIndex = 56;
            this.btn_CTHD.Text = "CHI TIẾT HÓA ĐƠN\r\n\r\n";
            this.btn_CTHD.UseVisualStyleBackColor = false;
            this.btn_CTHD.Click += new System.EventHandler(this.btn_CTHD_Click);
            // 
            // lstv_hoadon
            // 
            this.lstv_hoadon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lstv_hoadon.HideSelection = false;
            this.lstv_hoadon.Location = new System.Drawing.Point(0, -2);
            this.lstv_hoadon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstv_hoadon.Name = "lstv_hoadon";
            this.lstv_hoadon.Size = new System.Drawing.Size(684, 185);
            this.lstv_hoadon.TabIndex = 54;
            this.lstv_hoadon.UseCompatibleStateImageBehavior = false;
            this.lstv_hoadon.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.lstv_hoadon_ItemCheck);
            this.lstv_hoadon.SelectedIndexChanged += new System.EventHandler(this.lstv_hoadon_SelectedIndexChanged);
            // 
            // btn_XoaHD
            // 
            this.btn_XoaHD.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_XoaHD.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.btn_XoaHD.Location = new System.Drawing.Point(12, 246);
            this.btn_XoaHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XoaHD.Name = "btn_XoaHD";
            this.btn_XoaHD.Size = new System.Drawing.Size(199, 42);
            this.btn_XoaHD.TabIndex = 51;
            this.btn_XoaHD.Text = "XÓA HÓA ĐƠN";
            this.btn_XoaHD.UseVisualStyleBackColor = false;
            this.btn_XoaHD.Click += new System.EventHandler(this.btn_XoaHD_Click);
            // 
            // btn_ThemHD
            // 
            this.btn_ThemHD.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btn_ThemHD.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btn_ThemHD.Location = new System.Drawing.Point(559, 372);
            this.btn_ThemHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThemHD.Name = "btn_ThemHD";
            this.btn_ThemHD.Size = new System.Drawing.Size(207, 47);
            this.btn_ThemHD.TabIndex = 50;
            this.btn_ThemHD.Text = "THÊM HÓA ĐƠN";
            this.btn_ThemHD.UseVisualStyleBackColor = false;
            this.btn_ThemHD.Click += new System.EventHandler(this.btn_ThemHD_Click);
            // 
            // lbl_nv
            // 
            this.lbl_nv.AutoSize = true;
            this.lbl_nv.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_nv.Location = new System.Drawing.Point(29, 132);
            this.lbl_nv.Name = "lbl_nv";
            this.lbl_nv.Size = new System.Drawing.Size(125, 22);
            this.lbl_nv.TabIndex = 1;
            this.lbl_nv.Text = "* NHÂN VIÊN:";
            // 
            // btn_xuathd
            // 
            this.btn_xuathd.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_xuathd.Font = new System.Drawing.Font("Tahoma", 10.25F, System.Drawing.FontStyle.Bold);
            this.btn_xuathd.Location = new System.Drawing.Point(687, 214);
            this.btn_xuathd.Margin = new System.Windows.Forms.Padding(4);
            this.btn_xuathd.Name = "btn_xuathd";
            this.btn_xuathd.Size = new System.Drawing.Size(159, 42);
            this.btn_xuathd.TabIndex = 69;
            this.btn_xuathd.Text = "XUẤT HÓA ĐƠN";
            this.btn_xuathd.UseVisualStyleBackColor = false;
            this.btn_xuathd.Click += new System.EventHandler(this.btn_xuathd_Click);
            // 
            // pn_HD
            // 
            this.pn_HD.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pn_HD.Controls.Add(this.btn_addmakm);
            this.pn_HD.Controls.Add(this.cbo_makm);
            this.pn_HD.Controls.Add(this.lbl_makm);
            this.pn_HD.Controls.Add(this.lstv_hoadon);
            this.pn_HD.Controls.Add(this.btn_XoaHD);
            this.pn_HD.Controls.Add(this.btn_CTHD);
            this.pn_HD.Location = new System.Drawing.Point(1, 1);
            this.pn_HD.Margin = new System.Windows.Forms.Padding(4);
            this.pn_HD.Name = "pn_HD";
            this.pn_HD.Size = new System.Drawing.Size(687, 308);
            this.pn_HD.TabIndex = 70;
            this.pn_HD.Paint += new System.Windows.Forms.PaintEventHandler(this.pn_HD_Paint);
            // 
            // btn_addmakm
            // 
            this.btn_addmakm.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_addmakm.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.btn_addmakm.Location = new System.Drawing.Point(232, 246);
            this.btn_addmakm.Margin = new System.Windows.Forms.Padding(4);
            this.btn_addmakm.Name = "btn_addmakm";
            this.btn_addmakm.Size = new System.Drawing.Size(160, 42);
            this.btn_addmakm.TabIndex = 61;
            this.btn_addmakm.Text = "Áp mã giảm giá";
            this.btn_addmakm.UseVisualStyleBackColor = false;
            this.btn_addmakm.Click += new System.EventHandler(this.btn_addmakm_Click);
            // 
            // cbo_makm
            // 
            this.cbo_makm.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.cbo_makm.FormattingEnabled = true;
            this.cbo_makm.Location = new System.Drawing.Point(232, 203);
            this.cbo_makm.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_makm.Name = "cbo_makm";
            this.cbo_makm.Size = new System.Drawing.Size(331, 32);
            this.cbo_makm.TabIndex = 60;
            this.cbo_makm.SelectedIndexChanged += new System.EventHandler(this.cbo_makm_SelectedIndexChanged);
            // 
            // lbl_makm
            // 
            this.lbl_makm.AutoSize = true;
            this.lbl_makm.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_makm.Location = new System.Drawing.Point(4, 209);
            this.lbl_makm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_makm.Name = "lbl_makm";
            this.lbl_makm.Size = new System.Drawing.Size(222, 22);
            this.lbl_makm.TabIndex = 59;
            this.lbl_makm.Text = "* CHỌN MÃ KHUYỄN MÃI:";
            // 
            // pn_KH
            // 
            this.pn_KH.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pn_KH.Controls.Add(this.btn_XoaSach);
            this.pn_KH.Controls.Add(this.btn_SuaSL);
            this.pn_KH.Controls.Add(this.txt_tienkhtra);
            this.pn_KH.Controls.Add(this.label1);
            this.pn_KH.Controls.Add(this.lstv_ChiTietHoaDon);
            this.pn_KH.Controls.Add(this.lbl_TenKhachHang);
            this.pn_KH.Controls.Add(this.btn_xuathd);
            this.pn_KH.Controls.Add(this.txt_TenKhachHang);
            this.pn_KH.Location = new System.Drawing.Point(689, 1);
            this.pn_KH.Margin = new System.Windows.Forms.Padding(4);
            this.pn_KH.Name = "pn_KH";
            this.pn_KH.Size = new System.Drawing.Size(901, 271);
            this.pn_KH.TabIndex = 71;
            this.pn_KH.Paint += new System.Windows.Forms.PaintEventHandler(this.pn_KH_Paint);
            // 
            // txt_tienkhtra
            // 
            this.txt_tienkhtra.Enabled = false;
            this.txt_tienkhtra.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.txt_tienkhtra.Location = new System.Drawing.Point(235, 214);
            this.txt_tienkhtra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_tienkhtra.Name = "txt_tienkhtra";
            this.txt_tienkhtra.Size = new System.Drawing.Size(165, 32);
            this.txt_tienkhtra.TabIndex = 71;
            this.txt_tienkhtra.TextChanged += new System.EventHandler(this.txt_tienkhtra_TextChanged);
            this.txt_tienkhtra.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_tienkhtra_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.label1.Location = new System.Drawing.Point(4, 220);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 22);
            this.label1.TabIndex = 70;
            this.label1.Text = "* TIỀN KHÁCH HÀNG TRẢ:";
            // 
            // pn_XoaThem
            // 
            this.pn_XoaThem.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pn_XoaThem.Controls.Add(this.gb_ThemHD);
            this.pn_XoaThem.Location = new System.Drawing.Point(1, 299);
            this.pn_XoaThem.Margin = new System.Windows.Forms.Padding(4);
            this.pn_XoaThem.Name = "pn_XoaThem";
            this.pn_XoaThem.Size = new System.Drawing.Size(684, 422);
            this.pn_XoaThem.TabIndex = 72;
            // 
            // gb_ThemHD
            // 
            this.gb_ThemHD.Controls.Add(this.txt_nhanvien);
            this.gb_ThemHD.Controls.Add(this.dateTimePicker_NgayLap);
            this.gb_ThemHD.Controls.Add(this.lbl_mahd);
            this.gb_ThemHD.Controls.Add(this.lbl_TenKH);
            this.gb_ThemHD.Controls.Add(this.txt_TenKH);
            this.gb_ThemHD.Controls.Add(this.lbl_NgayLap);
            this.gb_ThemHD.Controls.Add(this.txt_MaHD);
            this.gb_ThemHD.Controls.Add(this.lbl_nv);
            this.gb_ThemHD.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.gb_ThemHD.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_ThemHD.Location = new System.Drawing.Point(0, 4);
            this.gb_ThemHD.Margin = new System.Windows.Forms.Padding(4);
            this.gb_ThemHD.Name = "gb_ThemHD";
            this.gb_ThemHD.Padding = new System.Windows.Forms.Padding(4);
            this.gb_ThemHD.Size = new System.Drawing.Size(672, 244);
            this.gb_ThemHD.TabIndex = 1;
            this.gb_ThemHD.TabStop = false;
            this.gb_ThemHD.Text = "THÊM HÓA ĐƠN";
            // 
            // txt_nhanvien
            // 
            this.txt_nhanvien.Enabled = false;
            this.txt_nhanvien.Location = new System.Drawing.Point(228, 132);
            this.txt_nhanvien.Margin = new System.Windows.Forms.Padding(4);
            this.txt_nhanvien.Name = "txt_nhanvien";
            this.txt_nhanvien.Size = new System.Drawing.Size(335, 32);
            this.txt_nhanvien.TabIndex = 37;
            // 
            // lbl_mahd
            // 
            this.lbl_mahd.AutoSize = true;
            this.lbl_mahd.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_mahd.Location = new System.Drawing.Point(29, 38);
            this.lbl_mahd.Name = "lbl_mahd";
            this.lbl_mahd.Size = new System.Drawing.Size(144, 22);
            this.lbl_mahd.TabIndex = 35;
            this.lbl_mahd.Text = "* MÃ HÓA ĐƠN:";
            // 
            // txt_MaHD
            // 
            this.txt_MaHD.Location = new System.Drawing.Point(228, 30);
            this.txt_MaHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_MaHD.Name = "txt_MaHD";
            this.txt_MaHD.ReadOnly = true;
            this.txt_MaHD.Size = new System.Drawing.Size(337, 32);
            this.txt_MaHD.TabIndex = 36;
            this.txt_MaHD.TextChanged += new System.EventHandler(this.txt_MaHD_TextChanged);
            // 
            // pn_ChonSach
            // 
            this.pn_ChonSach.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pn_ChonSach.Controls.Add(this.txt_timkiemmasach);
            this.pn_ChonSach.Controls.Add(this.lbl_timkiemms);
            this.pn_ChonSach.Controls.Add(this.lblChonSach);
            this.pn_ChonSach.Controls.Add(this.btn_ChonSach);
            this.pn_ChonSach.Controls.Add(this.lstv_ChonSach);
            this.pn_ChonSach.Controls.Add(this.nud_sl);
            this.pn_ChonSach.Controls.Add(this.btn_ThemHD);
            this.pn_ChonSach.Controls.Add(this.lbl_SoLuong);
            this.pn_ChonSach.Location = new System.Drawing.Point(688, 281);
            this.pn_ChonSach.Margin = new System.Windows.Forms.Padding(4);
            this.pn_ChonSach.Name = "pn_ChonSach";
            this.pn_ChonSach.Size = new System.Drawing.Size(902, 441);
            this.pn_ChonSach.TabIndex = 73;
            // 
            // txt_timkiemmasach
            // 
            this.txt_timkiemmasach.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_timkiemmasach.Location = new System.Drawing.Point(204, 44);
            this.txt_timkiemmasach.Margin = new System.Windows.Forms.Padding(4);
            this.txt_timkiemmasach.Name = "txt_timkiemmasach";
            this.txt_timkiemmasach.Size = new System.Drawing.Size(348, 32);
            this.txt_timkiemmasach.TabIndex = 72;
            this.txt_timkiemmasach.TextChanged += new System.EventHandler(this.txt_timkiemmasach_TextChanged);
            // 
            // lbl_timkiemms
            // 
            this.lbl_timkiemms.AutoSize = true;
            this.lbl_timkiemms.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.lbl_timkiemms.Location = new System.Drawing.Point(43, 52);
            this.lbl_timkiemms.Name = "lbl_timkiemms";
            this.lbl_timkiemms.Size = new System.Drawing.Size(154, 22);
            this.lbl_timkiemms.TabIndex = 71;
            this.lbl_timkiemms.Text = "Tìm kiếm mã sách";
            // 
            // lblChonSach
            // 
            this.lblChonSach.AutoSize = true;
            this.lblChonSach.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblChonSach.ForeColor = System.Drawing.Color.Black;
            this.lblChonSach.Location = new System.Drawing.Point(18, 16);
            this.lblChonSach.Name = "lblChonSach";
            this.lblChonSach.Size = new System.Drawing.Size(129, 24);
            this.lblChonSach.TabIndex = 70;
            this.lblChonSach.Text = "CHỌN SÁCH";
            // 
            // btn_SuaSL
            // 
            this.btn_SuaSL.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_SuaSL.Location = new System.Drawing.Point(418, 214);
            this.btn_SuaSL.Name = "btn_SuaSL";
            this.btn_SuaSL.Size = new System.Drawing.Size(75, 37);
            this.btn_SuaSL.TabIndex = 72;
            this.btn_SuaSL.Text = "SỬA SL";
            this.btn_SuaSL.UseVisualStyleBackColor = true;
            this.btn_SuaSL.Click += new System.EventHandler(this.btn_SuaSL_Click);
            // 
            // btn_XoaSach
            // 
            this.btn_XoaSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_XoaSach.Location = new System.Drawing.Point(526, 214);
            this.btn_XoaSach.Name = "btn_XoaSach";
            this.btn_XoaSach.Size = new System.Drawing.Size(63, 38);
            this.btn_XoaSach.TabIndex = 73;
            this.btn_XoaSach.Text = "XÓA";
            this.btn_XoaSach.UseVisualStyleBackColor = true;
            this.btn_XoaSach.Click += new System.EventHandler(this.btn_XoaSach_Click);
            // 
            // frmCTHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 724);
            this.Controls.Add(this.pn_ChonSach);
            this.Controls.Add(this.pn_XoaThem);
            this.Controls.Add(this.pn_KH);
            this.Controls.Add(this.pn_HD);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmCTHoaDon";
            this.Text = "frmCTHoaDon";
            this.Load += new System.EventHandler(this.frmCTHoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nud_sl)).EndInit();
            this.pn_HD.ResumeLayout(false);
            this.pn_HD.PerformLayout();
            this.pn_KH.ResumeLayout(false);
            this.pn_KH.PerformLayout();
            this.pn_XoaThem.ResumeLayout(false);
            this.gb_ThemHD.ResumeLayout(false);
            this.gb_ThemHD.PerformLayout();
            this.pn_ChonSach.ResumeLayout(false);
            this.pn_ChonSach.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txt_TenKhachHang;
        private System.Windows.Forms.Label lbl_TenKhachHang;
        private System.Windows.Forms.ListView lstv_ChonSach;
        private System.Windows.Forms.NumericUpDown nud_sl;
        private System.Windows.Forms.Label lbl_SoLuong;
        private System.Windows.Forms.Button btn_ChonSach;
        private System.Windows.Forms.DateTimePicker dateTimePicker_NgayLap;
        private System.Windows.Forms.Label lbl_NgayLap;
        private System.Windows.Forms.TextBox txt_TenKH;
        private System.Windows.Forms.Label lbl_TenKH;
        private System.Windows.Forms.ListView lstv_ChiTietHoaDon;
        private System.Windows.Forms.Button btn_CTHD;
        private System.Windows.Forms.ListView lstv_hoadon;
        private System.Windows.Forms.Button btn_XoaHD;
        private System.Windows.Forms.Button btn_ThemHD;
        private System.Windows.Forms.Label lbl_nv;
        private System.Windows.Forms.Button btn_xuathd;
        private System.Windows.Forms.Panel pn_HD;
        private System.Windows.Forms.Panel pn_KH;
        private System.Windows.Forms.Panel pn_XoaThem;
        private System.Windows.Forms.GroupBox gb_ThemHD;
        private System.Windows.Forms.Label lbl_mahd;
        private System.Windows.Forms.TextBox txt_MaHD;
        private System.Windows.Forms.Panel pn_ChonSach;
        private System.Windows.Forms.Label lblChonSach;
        private System.Windows.Forms.TextBox txt_timkiemmasach;
        private System.Windows.Forms.Label lbl_timkiemms;
        private System.Windows.Forms.TextBox txt_nhanvien;
        private System.Windows.Forms.TextBox txt_tienkhtra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_makm;
        private System.Windows.Forms.ComboBox cbo_makm;
        private System.Windows.Forms.Button btn_addmakm;
        private System.Windows.Forms.Button btn_XoaSach;
        private System.Windows.Forms.Button btn_SuaSL;
    }
}