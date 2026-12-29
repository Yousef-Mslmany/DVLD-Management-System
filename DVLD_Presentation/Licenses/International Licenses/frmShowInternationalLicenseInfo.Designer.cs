namespace DVLD.Licenses.International_Licenses
{
    partial class frmShowInternationalLicenseInfo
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
            this.ctrlDriverInternationalLicenseInfo1 = new DVLD.Licenses.International_Licenses.Controls.ctrlDriverInternationalLicenseInfo();
            this.lblDriverInternationLicenseInfo = new System.Windows.Forms.Label();
            this.pbShowDILInfo = new System.Windows.Forms.PictureBox();
            this.pbIntLicenseID = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowDILInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIntLicenseID)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrlDriverInternationalLicenseInfo1
            // 
            this.ctrlDriverInternationalLicenseInfo1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctrlDriverInternationalLicenseInfo1.Location = new System.Drawing.Point(12, 191);
            this.ctrlDriverInternationalLicenseInfo1.Name = "ctrlDriverInternationalLicenseInfo1";
            this.ctrlDriverInternationalLicenseInfo1.Size = new System.Drawing.Size(945, 330);
            this.ctrlDriverInternationalLicenseInfo1.TabIndex = 0;
            // 
            // lblDriverInternationLicenseInfo
            // 
            this.lblDriverInternationLicenseInfo.AutoSize = true;
            this.lblDriverInternationLicenseInfo.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDriverInternationLicenseInfo.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDriverInternationLicenseInfo.Location = new System.Drawing.Point(238, 143);
            this.lblDriverInternationLicenseInfo.Name = "lblDriverInternationLicenseInfo";
            this.lblDriverInternationLicenseInfo.Size = new System.Drawing.Size(484, 36);
            this.lblDriverInternationLicenseInfo.TabIndex = 24;
            this.lblDriverInternationLicenseInfo.Text = "Driver Internation License Info";
            // 
            // pbShowDILInfo
            // 
            this.pbShowDILInfo.Image = global::DVLD.Properties.Resources.LicenseView_400;
            this.pbShowDILInfo.Location = new System.Drawing.Point(407, 12);
            this.pbShowDILInfo.Name = "pbShowDILInfo";
            this.pbShowDILInfo.Size = new System.Drawing.Size(146, 122);
            this.pbShowDILInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbShowDILInfo.TabIndex = 23;
            this.pbShowDILInfo.TabStop = false;
            // 
            // pbIntLicenseID
            // 
            this.pbIntLicenseID.Image = global::DVLD.Properties.Resources.International_32;
            this.pbIntLicenseID.Location = new System.Drawing.Point(406, 12);
            this.pbIntLicenseID.Name = "pbIntLicenseID";
            this.pbIntLicenseID.Size = new System.Drawing.Size(32, 31);
            this.pbIntLicenseID.TabIndex = 119;
            this.pbIntLicenseID.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(819, 527);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 120;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowInternationalLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(961, 577);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pbIntLicenseID);
            this.Controls.Add(this.lblDriverInternationLicenseInfo);
            this.Controls.Add(this.pbShowDILInfo);
            this.Controls.Add(this.ctrlDriverInternationalLicenseInfo1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmShowInternationalLicenseInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "International Driver Info";
            this.Load += new System.EventHandler(this.frmShowInternationalLicenseInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbShowDILInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIntLicenseID)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrlDriverInternationalLicenseInfo ctrlDriverInternationalLicenseInfo1;
        private System.Windows.Forms.Label lblDriverInternationLicenseInfo;
        private System.Windows.Forms.PictureBox pbShowDILInfo;
        private System.Windows.Forms.PictureBox pbIntLicenseID;
        private System.Windows.Forms.Button btnClose;
    }
}