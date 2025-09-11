namespace QL_NhaSach
{
    partial class frmTacGia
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
            this.txt_matg = new System.Windows.Forms.TextBox();
            this.txt_tentg = new System.Windows.Forms.TextBox();
            this.dtgv_tacgia = new System.Windows.Forms.DataGridView();
            this.matg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tentg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_them = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_luu = new System.Windows.Forms.Button();
            this.lbl_tentg = new System.Windows.Forms.Label();
            this.lbl_matg = new System.Windows.Forms.Label();
            this.txt_timkiemtacgia = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_tacgia)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_matg
            // 
            this.txt_matg.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_matg.Location = new System.Drawing.Point(567, 42);
            this.txt_matg.Margin = new System.Windows.Forms.Padding(4);
            this.txt_matg.Name = "txt_matg";
            this.txt_matg.Size = new System.Drawing.Size(295, 32);
            this.txt_matg.TabIndex = 2;
            // 
            // txt_tentg
            // 
            this.txt_tentg.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_tentg.Location = new System.Drawing.Point(567, 124);
            this.txt_tentg.Margin = new System.Windows.Forms.Padding(4);
            this.txt_tentg.Name = "txt_tentg";
            this.txt_tentg.Size = new System.Drawing.Size(295, 32);
            this.txt_tentg.TabIndex = 3;
            // 
            // dtgv_tacgia
            // 
            this.dtgv_tacgia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_tacgia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.matg,
            this.tentg});
            this.dtgv_tacgia.GridColor = System.Drawing.Color.Black;
            this.dtgv_tacgia.Location = new System.Drawing.Point(331, 354);
            this.dtgv_tacgia.Margin = new System.Windows.Forms.Padding(4);
            this.dtgv_tacgia.Name = "dtgv_tacgia";
            this.dtgv_tacgia.RowHeadersWidth = 51;
            this.dtgv_tacgia.Size = new System.Drawing.Size(661, 281);
            this.dtgv_tacgia.TabIndex = 4;
            this.dtgv_tacgia.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_tacgia_CellClick);
            this.dtgv_tacgia.SelectionChanged += new System.EventHandler(this.dtgv_tacgia_SelectionChanged);
            // 
            // matg
            // 
            this.matg.DataPropertyName = "MATG";
            this.matg.HeaderText = "Mã tác giả";
            this.matg.MinimumWidth = 6;
            this.matg.Name = "matg";
            this.matg.Width = 150;
            // 
            // tentg
            // 
            this.tentg.DataPropertyName = "TENTG";
            this.tentg.HeaderText = "Tên tác giả";
            this.tentg.MinimumWidth = 6;
            this.tentg.Name = "tentg";
            this.tentg.Width = 301;
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_them.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_them.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_them.Image = global::QL_NhaSach.Properties.Resources.icons8_add_48;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(328, 278);
            this.btn_them.Margin = new System.Windows.Forms.Padding(4);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(183, 57);
            this.btn_them.TabIndex = 5;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_xoa.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_xoa.Image = global::QL_NhaSach.Properties.Resources.icons8_delete_48;
            this.btn_xoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xoa.Location = new System.Drawing.Point(519, 278);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(4);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(183, 57);
            this.btn_xoa.TabIndex = 6;
            this.btn_xoa.Text = "Xoá";
            this.btn_xoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_sua.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_sua.Image = global::QL_NhaSach.Properties.Resources.icons8_update_48;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(709, 278);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(4);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(183, 57);
            this.btn_sua.TabIndex = 7;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_luu.Location = new System.Drawing.Point(900, 278);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(4);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(183, 57);
            this.btn_luu.TabIndex = 19;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // lbl_tentg
            // 
            this.lbl_tentg.AutoSize = true;
            this.lbl_tentg.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tentg.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_tentg.Location = new System.Drawing.Point(395, 124);
            this.lbl_tentg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tentg.Name = "lbl_tentg";
            this.lbl_tentg.Size = new System.Drawing.Size(117, 25);
            this.lbl_tentg.TabIndex = 21;
            this.lbl_tentg.Text = "Tên tác giả";
            // 
            // lbl_matg
            // 
            this.lbl_matg.AutoSize = true;
            this.lbl_matg.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_matg.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_matg.Location = new System.Drawing.Point(395, 39);
            this.lbl_matg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_matg.Name = "lbl_matg";
            this.lbl_matg.Size = new System.Drawing.Size(109, 25);
            this.lbl_matg.TabIndex = 20;
            this.lbl_matg.Text = "Mã tác giả";
            // 
            // txt_timkiemtacgia
            // 
            this.txt_timkiemtacgia.Location = new System.Drawing.Point(567, 222);
            this.txt_timkiemtacgia.Name = "txt_timkiemtacgia";
            this.txt_timkiemtacgia.Size = new System.Drawing.Size(295, 22);
            this.txt_timkiemtacgia.TabIndex = 22;
            this.txt_timkiemtacgia.TextChanged += new System.EventHandler(this.txt_timkiemtacgia_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(397, 218);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 25);
            this.label1.TabIndex = 23;
            this.label1.Text = "Tìm tác giả :";
            // 
            // frmTacGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1353, 724);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_timkiemtacgia);
            this.Controls.Add(this.lbl_tentg);
            this.Controls.Add(this.lbl_matg);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.dtgv_tacgia);
            this.Controls.Add(this.txt_tentg);
            this.Controls.Add(this.txt_matg);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTacGia";
            this.Text = "frmTacGia";
            this.Load += new System.EventHandler(this.frmTacGia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_tacgia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_matg;
        private System.Windows.Forms.TextBox txt_tentg;
        private System.Windows.Forms.DataGridView dtgv_tacgia;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.DataGridViewTextBoxColumn matg;
        private System.Windows.Forms.DataGridViewTextBoxColumn tentg;
        private System.Windows.Forms.Label lbl_tentg;
        private System.Windows.Forms.Label lbl_matg;
        private System.Windows.Forms.TextBox txt_timkiemtacgia;
        private System.Windows.Forms.Label label1;
    }
}