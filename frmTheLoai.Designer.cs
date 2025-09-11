namespace QL_NhaSach
{
    partial class frmTheLoai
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
            this.txt_matl = new System.Windows.Forms.TextBox();
            this.txt_tentl = new System.Windows.Forms.TextBox();
            this.btn_them = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.dtgv_theloai = new System.Windows.Forms.DataGridView();
            this.matl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tentl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_luu = new System.Windows.Forms.Button();
            this.lbl_tentl = new System.Windows.Forms.Label();
            this.lbl_matl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_timtheloai = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_theloai)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_matl
            // 
            this.txt_matl.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_matl.Location = new System.Drawing.Point(632, 74);
            this.txt_matl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_matl.Name = "txt_matl";
            this.txt_matl.Size = new System.Drawing.Size(329, 32);
            this.txt_matl.TabIndex = 0;
            // 
            // txt_tentl
            // 
            this.txt_tentl.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_tentl.Location = new System.Drawing.Point(632, 159);
            this.txt_tentl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_tentl.Name = "txt_tentl";
            this.txt_tentl.Size = new System.Drawing.Size(329, 32);
            this.txt_tentl.TabIndex = 1;
            this.txt_tentl.TextChanged += new System.EventHandler(this.txt_tentl_TextChanged);
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_them.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_them.Image = global::QL_NhaSach.Properties.Resources.icons8_add_48;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(303, 305);
            this.btn_them.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(183, 57);
            this.btn_them.TabIndex = 2;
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
            this.btn_xoa.Location = new System.Drawing.Point(493, 305);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(183, 57);
            this.btn_xoa.TabIndex = 3;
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
            this.btn_sua.Location = new System.Drawing.Point(723, 305);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(183, 57);
            this.btn_sua.TabIndex = 4;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // dtgv_theloai
            // 
            this.dtgv_theloai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_theloai.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.matl,
            this.tentl});
            this.dtgv_theloai.Location = new System.Drawing.Point(303, 383);
            this.dtgv_theloai.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtgv_theloai.Name = "dtgv_theloai";
            this.dtgv_theloai.RowHeadersWidth = 51;
            this.dtgv_theloai.Size = new System.Drawing.Size(793, 281);
            this.dtgv_theloai.TabIndex = 9;
            this.dtgv_theloai.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_theloai_CellClick);
            this.dtgv_theloai.SelectionChanged += new System.EventHandler(this.dtgv_theloai_SelectionChanged);
            // 
            // matl
            // 
            this.matl.DataPropertyName = "MATL";
            this.matl.HeaderText = "Mã thể loại";
            this.matl.MinimumWidth = 6;
            this.matl.Name = "matl";
            this.matl.Width = 125;
            // 
            // tentl
            // 
            this.tentl.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.tentl.DataPropertyName = "TENTL";
            this.tentl.HeaderText = "Tên thể loại";
            this.tentl.MinimumWidth = 6;
            this.tentl.Name = "tentl";
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_luu.Location = new System.Drawing.Point(913, 305);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(183, 57);
            this.btn_luu.TabIndex = 10;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // lbl_tentl
            // 
            this.lbl_tentl.AutoSize = true;
            this.lbl_tentl.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tentl.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_tentl.Location = new System.Drawing.Point(465, 166);
            this.lbl_tentl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tentl.Name = "lbl_tentl";
            this.lbl_tentl.Size = new System.Drawing.Size(123, 25);
            this.lbl_tentl.TabIndex = 12;
            this.lbl_tentl.Text = "Tên thể loại";
            // 
            // lbl_matl
            // 
            this.lbl_matl.AutoSize = true;
            this.lbl_matl.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_matl.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_matl.Location = new System.Drawing.Point(465, 81);
            this.lbl_matl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_matl.Name = "lbl_matl";
            this.lbl_matl.Size = new System.Drawing.Size(115, 25);
            this.lbl_matl.TabIndex = 11;
            this.lbl_matl.Text = "Mã thể loại";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(465, 238);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 25);
            this.label1.TabIndex = 13;
            this.label1.Text = "Tìm thể loại :";
            // 
            // txt_timtheloai
            // 
            this.txt_timtheloai.Location = new System.Drawing.Point(632, 241);
            this.txt_timtheloai.Name = "txt_timtheloai";
            this.txt_timtheloai.Size = new System.Drawing.Size(329, 22);
            this.txt_timtheloai.TabIndex = 14;
            this.txt_timtheloai.TextChanged += new System.EventHandler(this.txt_timtheloai_TextChanged);
            // 
            // frmTheLoai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1353, 724);
            this.Controls.Add(this.txt_timtheloai);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_tentl);
            this.Controls.Add(this.lbl_matl);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.dtgv_theloai);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.txt_tentl);
            this.Controls.Add(this.txt_matl);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmTheLoai";
            this.Text = "frmTheLoai";
            this.Load += new System.EventHandler(this.frmTheLoai_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_theloai)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_matl;
        private System.Windows.Forms.TextBox txt_tentl;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.DataGridView dtgv_theloai;
        private System.Windows.Forms.DataGridViewTextBoxColumn matl;
        private System.Windows.Forms.DataGridViewTextBoxColumn tentl;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.Label lbl_tentl;
        private System.Windows.Forms.Label lbl_matl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_timtheloai;
    }
}