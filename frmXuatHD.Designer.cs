namespace QL_NhaSach
{
    partial class frmXuatHD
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
            this.crv_hd = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crv_hd
            // 
            this.crv_hd.ActiveViewIndex = -1;
            this.crv_hd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_hd.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_hd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crv_hd.Location = new System.Drawing.Point(0, 0);
            this.crv_hd.Name = "crv_hd";
            this.crv_hd.Size = new System.Drawing.Size(800, 450);
            this.crv_hd.TabIndex = 0;

            // 
            // frmXuatHD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.crv_hd = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crv_hd);
            this.Name = "frmXuatHD";
            this.Text = "frmXuatHD";
            this.ResumeLayout(false);
        }

        #endregion

        public CrystalDecisions.Windows.Forms.CrystalReportViewer crv_hd;
    }
}