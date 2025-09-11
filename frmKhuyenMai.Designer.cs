namespace QL_NhaSach
{
    partial class frmKhuyenMai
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
            this.lbl_makm = new System.Windows.Forms.Label();
            this.lbl_tenkm = new System.Windows.Forms.Label();
            this.lbl_mucgiamgia = new System.Windows.Forms.Label();
            this.lbl_ngaybd = new System.Windows.Forms.Label();
            this.lbl_ngayket = new System.Windows.Forms.Label();
            this.txt_makm = new System.Windows.Forms.TextBox();
            this.txt_tenkm = new System.Windows.Forms.TextBox();
            this.txt_mucgiamgia = new System.Windows.Forms.TextBox();
            this.dateTimePicker_ngaykt = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_ngaybd = new System.Windows.Forms.DateTimePicker();
            this.dtgv_km = new System.Windows.Forms.DataGridView();
            this.MAKM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TENKM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MUCGIAMGIA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ngaybd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NGAYKT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TINHTRANG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_luu = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_km)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_makm
            // 
            this.lbl_makm.AutoSize = true;
            this.lbl_makm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_makm.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_makm.Location = new System.Drawing.Point(144, 69);
            this.lbl_makm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_makm.Name = "lbl_makm";
            this.lbl_makm.Size = new System.Drawing.Size(158, 25);
            this.lbl_makm.TabIndex = 0;
            this.lbl_makm.Text = "Mã khuyến mãi";
            // 
            // lbl_tenkm
            // 
            this.lbl_tenkm.AutoSize = true;
            this.lbl_tenkm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_tenkm.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_tenkm.Location = new System.Drawing.Point(144, 121);
            this.lbl_tenkm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tenkm.Name = "lbl_tenkm";
            this.lbl_tenkm.Size = new System.Drawing.Size(165, 25);
            this.lbl_tenkm.TabIndex = 1;
            this.lbl_tenkm.Text = "Tên khuyễn mãi";
            // 
            // lbl_mucgiamgia
            // 
            this.lbl_mucgiamgia.AutoSize = true;
            this.lbl_mucgiamgia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_mucgiamgia.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_mucgiamgia.Location = new System.Drawing.Point(144, 170);
            this.lbl_mucgiamgia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_mucgiamgia.Name = "lbl_mucgiamgia";
            this.lbl_mucgiamgia.Size = new System.Drawing.Size(140, 25);
            this.lbl_mucgiamgia.TabIndex = 2;
            this.lbl_mucgiamgia.Text = "Mức giảm giá";
            // 
            // lbl_ngaybd
            // 
            this.lbl_ngaybd.AutoSize = true;
            this.lbl_ngaybd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_ngaybd.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_ngaybd.Location = new System.Drawing.Point(776, 69);
            this.lbl_ngaybd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_ngaybd.Name = "lbl_ngaybd";
            this.lbl_ngaybd.Size = new System.Drawing.Size(140, 25);
            this.lbl_ngaybd.TabIndex = 3;
            this.lbl_ngaybd.Text = "Ngày bắt đầu";
            // 
            // lbl_ngayket
            // 
            this.lbl_ngayket.AutoSize = true;
            this.lbl_ngayket.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_ngayket.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_ngayket.Location = new System.Drawing.Point(776, 121);
            this.lbl_ngayket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_ngayket.Name = "lbl_ngayket";
            this.lbl_ngayket.Size = new System.Drawing.Size(144, 25);
            this.lbl_ngayket.TabIndex = 4;
            this.lbl_ngayket.Text = "Ngày kết thúc";
            // 
            // txt_makm
            // 
            this.txt_makm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_makm.Location = new System.Drawing.Point(313, 68);
            this.txt_makm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_makm.Name = "txt_makm";
            this.txt_makm.Size = new System.Drawing.Size(259, 31);
            this.txt_makm.TabIndex = 6;
            // 
            // txt_tenkm
            // 
            this.txt_tenkm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_tenkm.Location = new System.Drawing.Point(313, 119);
            this.txt_tenkm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_tenkm.Name = "txt_tenkm";
            this.txt_tenkm.Size = new System.Drawing.Size(259, 31);
            this.txt_tenkm.TabIndex = 7;
            // 
            // txt_mucgiamgia
            // 
            this.txt_mucgiamgia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_mucgiamgia.Location = new System.Drawing.Point(313, 169);
            this.txt_mucgiamgia.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_mucgiamgia.Name = "txt_mucgiamgia";
            this.txt_mucgiamgia.Size = new System.Drawing.Size(259, 31);
            this.txt_mucgiamgia.TabIndex = 8;
            this.txt_mucgiamgia.TextChanged += new System.EventHandler(this.txt_mucgiamgia_TextChanged);
            this.txt_mucgiamgia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_mucgiamgia_KeyPress);
            // 
            // dateTimePicker_ngaykt
            // 
            this.dateTimePicker_ngaykt.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dateTimePicker_ngaykt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.dateTimePicker_ngaykt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_ngaykt.Location = new System.Drawing.Point(924, 121);
            this.dateTimePicker_ngaykt.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePicker_ngaykt.Name = "dateTimePicker_ngaykt";
            this.dateTimePicker_ngaykt.Size = new System.Drawing.Size(251, 31);
            this.dateTimePicker_ngaykt.TabIndex = 9;
            this.dateTimePicker_ngaykt.Value = new System.DateTime(2024, 12, 14, 20, 46, 38, 0);
            // 
            // dateTimePicker_ngaybd
            // 
            this.dateTimePicker_ngaybd.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dateTimePicker_ngaybd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.dateTimePicker_ngaybd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_ngaybd.Location = new System.Drawing.Point(924, 69);
            this.dateTimePicker_ngaybd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePicker_ngaybd.Name = "dateTimePicker_ngaybd";
            this.dateTimePicker_ngaybd.Size = new System.Drawing.Size(251, 31);
            this.dateTimePicker_ngaybd.TabIndex = 10;
            this.dateTimePicker_ngaybd.ValueChanged += new System.EventHandler(this.dateTimePicker_ngaykt_ValueChanged);
            // 
            // dtgv_km
            // 
            this.dtgv_km.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_km.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MAKM,
            this.TENKM,
            this.MUCGIAMGIA,
            this.Ngaybd,
            this.NGAYKT,
            this.TINHTRANG});
            this.dtgv_km.Location = new System.Drawing.Point(128, 331);
            this.dtgv_km.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtgv_km.Name = "dtgv_km";
            this.dtgv_km.RowHeadersWidth = 51;
            this.dtgv_km.Size = new System.Drawing.Size(1127, 345);
            this.dtgv_km.TabIndex = 12;
            this.dtgv_km.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_km_CellClick);
            this.dtgv_km.SelectionChanged += new System.EventHandler(this.dtgv_km_SelectionChanged);
            // 
            // MAKM
            // 
            this.MAKM.DataPropertyName = "MAKM";
            this.MAKM.HeaderText = "MÃ KM";
            this.MAKM.MinimumWidth = 6;
            this.MAKM.Name = "MAKM";
            this.MAKM.Width = 125;
            // 
            // TENKM
            // 
            this.TENKM.DataPropertyName = "TENKM";
            this.TENKM.HeaderText = "TÊN KM";
            this.TENKM.MinimumWidth = 6;
            this.TENKM.Name = "TENKM";
            this.TENKM.Width = 200;
            // 
            // MUCGIAMGIA
            // 
            this.MUCGIAMGIA.DataPropertyName = "PhanTramGiam";
            this.MUCGIAMGIA.HeaderText = "MỨC GIẢM GIÁ";
            this.MUCGIAMGIA.MinimumWidth = 6;
            this.MUCGIAMGIA.Name = "MUCGIAMGIA";
            this.MUCGIAMGIA.Width = 150;
            // 
            // Ngaybd
            // 
            this.Ngaybd.DataPropertyName = "NgayBatDau";
            this.Ngaybd.HeaderText = "NGÀY BĐ";
            this.Ngaybd.MinimumWidth = 6;
            this.Ngaybd.Name = "Ngaybd";
            this.Ngaybd.Width = 125;
            // 
            // NGAYKT
            // 
            this.NGAYKT.DataPropertyName = "NgayKetThuc";
            this.NGAYKT.HeaderText = "NGÀY KT";
            this.NGAYKT.MinimumWidth = 6;
            this.NGAYKT.Name = "NGAYKT";
            this.NGAYKT.Width = 125;
            // 
            // TINHTRANG
            // 
            this.TINHTRANG.DataPropertyName = "TINHTRANG";
            this.TINHTRANG.HeaderText = "TÌNH TRẠNG";
            this.TINHTRANG.MinimumWidth = 6;
            this.TINHTRANG.Name = "TINHTRANG";
            this.TINHTRANG.Width = 125;
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_luu.Location = new System.Drawing.Point(972, 267);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(183, 57);
            this.btn_luu.TabIndex = 11;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_sua.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_sua.Image = global::QL_NhaSach.Properties.Resources.icons8_update_48;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(712, 267);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(183, 57);
            this.btn_sua.TabIndex = 11;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_xoa.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_xoa.Image = global::QL_NhaSach.Properties.Resources.icons8_delete_48;
            this.btn_xoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xoa.Location = new System.Drawing.Point(464, 267);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(183, 57);
            this.btn_xoa.TabIndex = 11;
            this.btn_xoa.Text = "Xoá";
            this.btn_xoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_them.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_them.Image = global::QL_NhaSach.Properties.Resources.icons8_add_48;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(229, 267);
            this.btn_them.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(183, 57);
            this.btn_them.TabIndex = 11;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // frmKhuyenMai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 724);
            this.Controls.Add(this.dtgv_km);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.dateTimePicker_ngaybd);
            this.Controls.Add(this.dateTimePicker_ngaykt);
            this.Controls.Add(this.txt_mucgiamgia);
            this.Controls.Add(this.txt_tenkm);
            this.Controls.Add(this.txt_makm);
            this.Controls.Add(this.lbl_ngayket);
            this.Controls.Add(this.lbl_ngaybd);
            this.Controls.Add(this.lbl_mucgiamgia);
            this.Controls.Add(this.lbl_tenkm);
            this.Controls.Add(this.lbl_makm);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmKhuyenMai";
            this.Text = "frmKhuyenMai";
            this.Load += new System.EventHandler(this.frmKhuyenMai_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_km)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_makm;
        private System.Windows.Forms.Label lbl_tenkm;
        private System.Windows.Forms.Label lbl_mucgiamgia;
        private System.Windows.Forms.Label lbl_ngaybd;
        private System.Windows.Forms.Label lbl_ngayket;
        private System.Windows.Forms.TextBox txt_makm;
        private System.Windows.Forms.TextBox txt_tenkm;
        private System.Windows.Forms.TextBox txt_mucgiamgia;
        private System.Windows.Forms.DateTimePicker dateTimePicker_ngaykt;
        private System.Windows.Forms.DateTimePicker dateTimePicker_ngaybd;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.DataGridView dtgv_km;
        private System.Windows.Forms.DataGridViewTextBoxColumn MAKM;
        private System.Windows.Forms.DataGridViewTextBoxColumn TENKM;
        private System.Windows.Forms.DataGridViewTextBoxColumn MUCGIAMGIA;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ngaybd;
        private System.Windows.Forms.DataGridViewTextBoxColumn NGAYKT;
        private System.Windows.Forms.DataGridViewTextBoxColumn TINHTRANG;
    }
}