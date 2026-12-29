namespace DVLD.Applications.Releas_Detained_License
{
    partial class frmReleaseDetainedLicenseApplication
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
            this.btnRelease = new System.Windows.Forms.Button();
            this.llShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbDetainInfo = new System.Windows.Forms.GroupBox();
            this.pbApplicationID = new System.Windows.Forms.PictureBox();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.ApplicationID = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.pbTotalFees = new System.Windows.Forms.PictureBox();
            this.TotalFees = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.pbApplicationFees = new System.Windows.Forms.PictureBox();
            this.ApplicationFees = new System.Windows.Forms.Label();
            this.lblFineFees = new System.Windows.Forms.Label();
            this.pbLicenseID = new System.Windows.Forms.PictureBox();
            this.pbCreatedBy = new System.Windows.Forms.PictureBox();
            this.pbFineFees = new System.Windows.Forms.PictureBox();
            this.pbDetainDate = new System.Windows.Forms.PictureBox();
            this.pbDetainID = new System.Windows.Forms.PictureBox();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.LicenseID = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblDetainDate = new System.Windows.Forms.Label();
            this.lblDetainID = new System.Windows.Forms.Label();
            this.FineFees = new System.Windows.Forms.Label();
            this.DetainDate = new System.Windows.Forms.Label();
            this.DetainID = new System.Windows.Forms.Label();
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbDetainInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFineFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainID)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRelease
            // 
            this.btnRelease.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRelease.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelease.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRelease.Image = global::DVLD.Properties.Resources.Release_Detained_License_322;
            this.btnRelease.Location = new System.Drawing.Point(823, 858);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(130, 38);
            this.btnRelease.TabIndex = 59;
            this.btnRelease.Text = "Release";
            this.btnRelease.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRelease.UseVisualStyleBackColor = true;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // llShowLicensesInfo
            // 
            this.llShowLicensesInfo.AutoSize = true;
            this.llShowLicensesInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowLicensesInfo.Location = new System.Drawing.Point(250, 864);
            this.llShowLicensesInfo.Name = "llShowLicensesInfo";
            this.llShowLicensesInfo.Size = new System.Drawing.Size(180, 24);
            this.llShowLicensesInfo.TabIndex = 58;
            this.llShowLicensesInfo.TabStop = true;
            this.llShowLicensesInfo.Text = "Show Licenses Info";
            this.llShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicensesInfo_LinkClicked);
            // 
            // llShowLicensesHistory
            // 
            this.llShowLicensesHistory.AutoSize = true;
            this.llShowLicensesHistory.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowLicensesHistory.Location = new System.Drawing.Point(17, 864);
            this.llShowLicensesHistory.Name = "llShowLicensesHistory";
            this.llShowLicensesHistory.Size = new System.Drawing.Size(208, 24);
            this.llShowLicensesHistory.TabIndex = 57;
            this.llShowLicensesHistory.TabStop = true;
            this.llShowLicensesHistory.Text = "Show Licenses History";
            this.llShowLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicensesHistory_LinkClicked);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(687, 858);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 56;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gbDetainInfo
            // 
            this.gbDetainInfo.Controls.Add(this.pbApplicationID);
            this.gbDetainInfo.Controls.Add(this.lblApplicationID);
            this.gbDetainInfo.Controls.Add(this.ApplicationID);
            this.gbDetainInfo.Controls.Add(this.lblTotalFees);
            this.gbDetainInfo.Controls.Add(this.pbTotalFees);
            this.gbDetainInfo.Controls.Add(this.TotalFees);
            this.gbDetainInfo.Controls.Add(this.lblApplicationFees);
            this.gbDetainInfo.Controls.Add(this.pbApplicationFees);
            this.gbDetainInfo.Controls.Add(this.ApplicationFees);
            this.gbDetainInfo.Controls.Add(this.lblFineFees);
            this.gbDetainInfo.Controls.Add(this.pbLicenseID);
            this.gbDetainInfo.Controls.Add(this.pbCreatedBy);
            this.gbDetainInfo.Controls.Add(this.pbFineFees);
            this.gbDetainInfo.Controls.Add(this.pbDetainDate);
            this.gbDetainInfo.Controls.Add(this.pbDetainID);
            this.gbDetainInfo.Controls.Add(this.CreatedBy);
            this.gbDetainInfo.Controls.Add(this.LicenseID);
            this.gbDetainInfo.Controls.Add(this.lblCreatedBy);
            this.gbDetainInfo.Controls.Add(this.lblLicenseID);
            this.gbDetainInfo.Controls.Add(this.lblDetainDate);
            this.gbDetainInfo.Controls.Add(this.lblDetainID);
            this.gbDetainInfo.Controls.Add(this.FineFees);
            this.gbDetainInfo.Controls.Add(this.DetainDate);
            this.gbDetainInfo.Controls.Add(this.DetainID);
            this.gbDetainInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gbDetainInfo.Location = new System.Drawing.Point(12, 592);
            this.gbDetainInfo.Name = "gbDetainInfo";
            this.gbDetainInfo.Size = new System.Drawing.Size(942, 238);
            this.gbDetainInfo.TabIndex = 55;
            this.gbDetainInfo.TabStop = false;
            this.gbDetainInfo.Text = "Detain Info";
            // 
            // pbApplicationID
            // 
            this.pbApplicationID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbApplicationID.Location = new System.Drawing.Point(720, 188);
            this.pbApplicationID.Name = "pbApplicationID";
            this.pbApplicationID.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationID.TabIndex = 130;
            this.pbApplicationID.TabStop = false;
            // 
            // lblApplicationID
            // 
            this.lblApplicationID.AutoSize = true;
            this.lblApplicationID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblApplicationID.Location = new System.Drawing.Point(770, 195);
            this.lblApplicationID.Name = "lblApplicationID";
            this.lblApplicationID.Size = new System.Drawing.Size(62, 24);
            this.lblApplicationID.TabIndex = 129;
            this.lblApplicationID.Text = "[????]";
            // 
            // ApplicationID
            // 
            this.ApplicationID.AutoSize = true;
            this.ApplicationID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ApplicationID.Location = new System.Drawing.Point(546, 195);
            this.ApplicationID.Name = "ApplicationID";
            this.ApplicationID.Size = new System.Drawing.Size(162, 24);
            this.ApplicationID.TabIndex = 128;
            this.ApplicationID.Text = "Application ID:";
            // 
            // lblTotalFees
            // 
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblTotalFees.Location = new System.Drawing.Point(278, 195);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Size = new System.Drawing.Size(70, 24);
            this.lblTotalFees.TabIndex = 127;
            this.lblTotalFees.Text = "[$$$$]";
            // 
            // pbTotalFees
            // 
            this.pbTotalFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbTotalFees.Location = new System.Drawing.Point(223, 197);
            this.pbTotalFees.Name = "pbTotalFees";
            this.pbTotalFees.Size = new System.Drawing.Size(32, 32);
            this.pbTotalFees.TabIndex = 126;
            this.pbTotalFees.TabStop = false;
            // 
            // TotalFees
            // 
            this.TotalFees.AutoSize = true;
            this.TotalFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.TotalFees.Location = new System.Drawing.Point(21, 195);
            this.TotalFees.Name = "TotalFees";
            this.TotalFees.Size = new System.Drawing.Size(119, 24);
            this.TotalFees.TabIndex = 125;
            this.TotalFees.Text = "Total Fees:";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblApplicationFees.Location = new System.Drawing.Point(278, 145);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(70, 24);
            this.lblApplicationFees.TabIndex = 124;
            this.lblApplicationFees.Text = "[$$$$]";
            // 
            // pbApplicationFees
            // 
            this.pbApplicationFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbApplicationFees.Location = new System.Drawing.Point(223, 145);
            this.pbApplicationFees.Name = "pbApplicationFees";
            this.pbApplicationFees.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationFees.TabIndex = 123;
            this.pbApplicationFees.TabStop = false;
            // 
            // ApplicationFees
            // 
            this.ApplicationFees.AutoSize = true;
            this.ApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ApplicationFees.Location = new System.Drawing.Point(21, 145);
            this.ApplicationFees.Name = "ApplicationFees";
            this.ApplicationFees.Size = new System.Drawing.Size(183, 24);
            this.ApplicationFees.TabIndex = 122;
            this.ApplicationFees.Text = "Application Fees:";
            // 
            // lblFineFees
            // 
            this.lblFineFees.AutoSize = true;
            this.lblFineFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblFineFees.Location = new System.Drawing.Point(770, 145);
            this.lblFineFees.Name = "lblFineFees";
            this.lblFineFees.Size = new System.Drawing.Size(70, 24);
            this.lblFineFees.TabIndex = 121;
            this.lblFineFees.Text = "[$$$$]";
            // 
            // pbLicenseID
            // 
            this.pbLicenseID.Image = global::DVLD.Properties.Resources.LocalDriving_License;
            this.pbLicenseID.Location = new System.Drawing.Point(720, 41);
            this.pbLicenseID.Name = "pbLicenseID";
            this.pbLicenseID.Size = new System.Drawing.Size(32, 32);
            this.pbLicenseID.TabIndex = 120;
            this.pbLicenseID.TabStop = false;
            // 
            // pbCreatedBy
            // 
            this.pbCreatedBy.Image = global::DVLD.Properties.Resources.User_32__2;
            this.pbCreatedBy.Location = new System.Drawing.Point(720, 90);
            this.pbCreatedBy.Name = "pbCreatedBy";
            this.pbCreatedBy.Size = new System.Drawing.Size(32, 32);
            this.pbCreatedBy.TabIndex = 119;
            this.pbCreatedBy.TabStop = false;
            // 
            // pbFineFees
            // 
            this.pbFineFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbFineFees.Location = new System.Drawing.Point(720, 139);
            this.pbFineFees.Name = "pbFineFees";
            this.pbFineFees.Size = new System.Drawing.Size(32, 32);
            this.pbFineFees.TabIndex = 116;
            this.pbFineFees.TabStop = false;
            // 
            // pbDetainDate
            // 
            this.pbDetainDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbDetainDate.Location = new System.Drawing.Point(223, 93);
            this.pbDetainDate.Name = "pbDetainDate";
            this.pbDetainDate.Size = new System.Drawing.Size(32, 32);
            this.pbDetainDate.TabIndex = 113;
            this.pbDetainDate.TabStop = false;
            // 
            // pbDetainID
            // 
            this.pbDetainID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbDetainID.Location = new System.Drawing.Point(223, 41);
            this.pbDetainID.Name = "pbDetainID";
            this.pbDetainID.Size = new System.Drawing.Size(32, 32);
            this.pbDetainID.TabIndex = 92;
            this.pbDetainID.TabStop = false;
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CreatedBy.Location = new System.Drawing.Point(546, 95);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(128, 24);
            this.CreatedBy.TabIndex = 15;
            this.CreatedBy.Text = "Created By:";
            // 
            // LicenseID
            // 
            this.LicenseID.AutoSize = true;
            this.LicenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.LicenseID.Location = new System.Drawing.Point(546, 45);
            this.LicenseID.Name = "LicenseID";
            this.LicenseID.Size = new System.Drawing.Size(123, 24);
            this.LicenseID.TabIndex = 13;
            this.LicenseID.Text = "License ID:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblCreatedBy.Location = new System.Drawing.Point(770, 95);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(62, 24);
            this.lblCreatedBy.TabIndex = 10;
            this.lblCreatedBy.Text = "[????]";
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.AutoSize = true;
            this.lblLicenseID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblLicenseID.Location = new System.Drawing.Point(770, 45);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(62, 24);
            this.lblLicenseID.TabIndex = 9;
            this.lblLicenseID.Text = "[????]";
            // 
            // lblDetainDate
            // 
            this.lblDetainDate.AutoSize = true;
            this.lblDetainDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblDetainDate.Location = new System.Drawing.Point(278, 95);
            this.lblDetainDate.Name = "lblDetainDate";
            this.lblDetainDate.Size = new System.Drawing.Size(114, 24);
            this.lblDetainDate.TabIndex = 5;
            this.lblDetainDate.Text = "[??/??/????]";
            // 
            // lblDetainID
            // 
            this.lblDetainID.AutoSize = true;
            this.lblDetainID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblDetainID.Location = new System.Drawing.Point(278, 45);
            this.lblDetainID.Name = "lblDetainID";
            this.lblDetainID.Size = new System.Drawing.Size(62, 24);
            this.lblDetainID.TabIndex = 4;
            this.lblDetainID.Text = "[????]";
            // 
            // FineFees
            // 
            this.FineFees.AutoSize = true;
            this.FineFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.FineFees.Location = new System.Drawing.Point(546, 145);
            this.FineFees.Name = "FineFees";
            this.FineFees.Size = new System.Drawing.Size(112, 24);
            this.FineFees.TabIndex = 3;
            this.FineFees.Text = "Fine Fees:";
            // 
            // DetainDate
            // 
            this.DetainDate.AutoSize = true;
            this.DetainDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.DetainDate.Location = new System.Drawing.Point(21, 95);
            this.DetainDate.Name = "DetainDate";
            this.DetainDate.Size = new System.Drawing.Size(136, 24);
            this.DetainDate.TabIndex = 1;
            this.DetainDate.Text = "Detain Date:";
            // 
            // DetainID
            // 
            this.DetainID.AutoSize = true;
            this.DetainID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.DetainID.Location = new System.Drawing.Point(21, 45);
            this.DetainID.Name = "DetainID";
            this.DetainID.Size = new System.Drawing.Size(114, 24);
            this.DetainID.TabIndex = 0;
            this.DetainID.Text = "Detain ID:";
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(12, 78);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(945, 508);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 54;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTitle.Location = new System.Drawing.Point(249, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(467, 42);
            this.lblTitle.TabIndex = 60;
            this.lblTitle.Text = "Release Detained License";
            // 
            // frmReleaseDetainedLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(964, 908);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.llShowLicensesInfo);
            this.Controls.Add(this.llShowLicensesHistory);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbDetainInfo);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmReleaseDetainedLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Release Detained License";
            this.Load += new System.EventHandler(this.frmReleaseDetainedLicenseApplication_Load);
            this.gbDetainInfo.ResumeLayout(false);
            this.gbDetainInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFineFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainID)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.LinkLabel llShowLicensesInfo;
        private System.Windows.Forms.LinkLabel llShowLicensesHistory;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox gbDetainInfo;
        private System.Windows.Forms.PictureBox pbLicenseID;
        private System.Windows.Forms.PictureBox pbCreatedBy;
        private System.Windows.Forms.PictureBox pbFineFees;
        private System.Windows.Forms.PictureBox pbDetainDate;
        private System.Windows.Forms.PictureBox pbDetainID;
        private System.Windows.Forms.Label CreatedBy;
        private System.Windows.Forms.Label LicenseID;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblDetainDate;
        private System.Windows.Forms.Label lblDetainID;
        private System.Windows.Forms.Label FineFees;
        private System.Windows.Forms.Label DetainDate;
        private System.Windows.Forms.Label DetainID;
        private Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFineFees;
        private System.Windows.Forms.PictureBox pbApplicationID;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label ApplicationID;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.PictureBox pbTotalFees;
        private System.Windows.Forms.Label TotalFees;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.PictureBox pbApplicationFees;
        private System.Windows.Forms.Label ApplicationFees;
    }
}