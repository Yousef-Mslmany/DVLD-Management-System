namespace DVLD.Applications.Repleace_Lost_Or_Damaged_License
{
    partial class frmReplaceLostOrDamagedLicense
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
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            this.llShowNewLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnIssueReplacement = new System.Windows.Forms.Button();
            this.gbApplicationInfoforLicenseReplacement = new System.Windows.Forms.GroupBox();
            this.pbOldLicenseID = new System.Windows.Forms.PictureBox();
            this.pbCreatedBy = new System.Windows.Forms.PictureBox();
            this.pbReplacedLicenseID = new System.Windows.Forms.PictureBox();
            this.pbApplicationFees = new System.Windows.Forms.PictureBox();
            this.pbApplicationDate = new System.Windows.Forms.PictureBox();
            this.pbIRApplicationID = new System.Windows.Forms.PictureBox();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.OldLicenseID = new System.Windows.Forms.Label();
            this.ReplacedLicenseID = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.lblReplacedLicenseID = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblLRApplicationID = new System.Windows.Forms.Label();
            this.ApplicationFees = new System.Windows.Forms.Label();
            this.ApplicationDate = new System.Windows.Forms.Label();
            this.LRApplicationID = new System.Windows.Forms.Label();
            this.gbReplacementFor = new System.Windows.Forms.GroupBox();
            this.rbLostLicense = new System.Windows.Forms.RadioButton();
            this.rbDamagedLicense = new System.Windows.Forms.RadioButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbApplicationInfoforLicenseReplacement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOldLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbReplacedLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIRApplicationID)).BeginInit();
            this.gbReplacementFor.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(12, 76);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(945, 508);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            // 
            // llShowNewLicensesInfo
            // 
            this.llShowNewLicensesInfo.AutoSize = true;
            this.llShowNewLicensesInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowNewLicensesInfo.Location = new System.Drawing.Point(251, 801);
            this.llShowNewLicensesInfo.Name = "llShowNewLicensesInfo";
            this.llShowNewLicensesInfo.Size = new System.Drawing.Size(225, 24);
            this.llShowNewLicensesInfo.TabIndex = 45;
            this.llShowNewLicensesInfo.TabStop = true;
            this.llShowNewLicensesInfo.Text = "Show New Licenses Info";
            this.llShowNewLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowNewLicensesInfo_LinkClicked);
            // 
            // llShowLicensesHistory
            // 
            this.llShowLicensesHistory.AutoSize = true;
            this.llShowLicensesHistory.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowLicensesHistory.Location = new System.Drawing.Point(18, 801);
            this.llShowLicensesHistory.Name = "llShowLicensesHistory";
            this.llShowLicensesHistory.Size = new System.Drawing.Size(208, 24);
            this.llShowLicensesHistory.TabIndex = 44;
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
            this.btnClose.Location = new System.Drawing.Point(624, 795);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 43;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnIssueReplacement
            // 
            this.btnIssueReplacement.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnIssueReplacement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnIssueReplacement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueReplacement.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueReplacement.Image = global::DVLD.Properties.Resources.Renew_Driving_License_322;
            this.btnIssueReplacement.Location = new System.Drawing.Point(760, 795);
            this.btnIssueReplacement.Name = "btnIssueReplacement";
            this.btnIssueReplacement.Size = new System.Drawing.Size(194, 38);
            this.btnIssueReplacement.TabIndex = 42;
            this.btnIssueReplacement.Text = "Issue Replacement";
            this.btnIssueReplacement.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIssueReplacement.UseVisualStyleBackColor = true;
            this.btnIssueReplacement.Click += new System.EventHandler(this.btnIssueReplacement_Click);
            // 
            // gbApplicationInfoforLicenseReplacement
            // 
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.pbOldLicenseID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.pbCreatedBy);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.pbReplacedLicenseID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.pbApplicationFees);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.pbApplicationDate);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.pbIRApplicationID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.CreatedBy);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.OldLicenseID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.ReplacedLicenseID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.lblCreatedBy);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.lblOldLicenseID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.lblReplacedLicenseID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.lblApplicationFees);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.lblApplicationDate);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.lblLRApplicationID);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.ApplicationFees);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.ApplicationDate);
            this.gbApplicationInfoforLicenseReplacement.Controls.Add(this.LRApplicationID);
            this.gbApplicationInfoforLicenseReplacement.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gbApplicationInfoforLicenseReplacement.Location = new System.Drawing.Point(12, 590);
            this.gbApplicationInfoforLicenseReplacement.Name = "gbApplicationInfoforLicenseReplacement";
            this.gbApplicationInfoforLicenseReplacement.Size = new System.Drawing.Size(942, 193);
            this.gbApplicationInfoforLicenseReplacement.TabIndex = 41;
            this.gbApplicationInfoforLicenseReplacement.TabStop = false;
            this.gbApplicationInfoforLicenseReplacement.Text = "Application Info for License Replacement";
            // 
            // pbOldLicenseID
            // 
            this.pbOldLicenseID.Image = global::DVLD.Properties.Resources.LocalDriving_License;
            this.pbOldLicenseID.Location = new System.Drawing.Point(689, 92);
            this.pbOldLicenseID.Name = "pbOldLicenseID";
            this.pbOldLicenseID.Size = new System.Drawing.Size(32, 32);
            this.pbOldLicenseID.TabIndex = 120;
            this.pbOldLicenseID.TabStop = false;
            // 
            // pbCreatedBy
            // 
            this.pbCreatedBy.Image = global::DVLD.Properties.Resources.User_32__2;
            this.pbCreatedBy.Location = new System.Drawing.Point(689, 147);
            this.pbCreatedBy.Name = "pbCreatedBy";
            this.pbCreatedBy.Size = new System.Drawing.Size(32, 32);
            this.pbCreatedBy.TabIndex = 119;
            this.pbCreatedBy.TabStop = false;
            // 
            // pbReplacedLicenseID
            // 
            this.pbReplacedLicenseID.Image = global::DVLD.Properties.Resources.International_32;
            this.pbReplacedLicenseID.Location = new System.Drawing.Point(689, 37);
            this.pbReplacedLicenseID.Name = "pbReplacedLicenseID";
            this.pbReplacedLicenseID.Size = new System.Drawing.Size(32, 32);
            this.pbReplacedLicenseID.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbReplacedLicenseID.TabIndex = 117;
            this.pbReplacedLicenseID.TabStop = false;
            // 
            // pbApplicationFees
            // 
            this.pbApplicationFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbApplicationFees.Location = new System.Drawing.Point(222, 147);
            this.pbApplicationFees.Name = "pbApplicationFees";
            this.pbApplicationFees.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationFees.TabIndex = 116;
            this.pbApplicationFees.TabStop = false;
            // 
            // pbApplicationDate
            // 
            this.pbApplicationDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbApplicationDate.Location = new System.Drawing.Point(222, 92);
            this.pbApplicationDate.Name = "pbApplicationDate";
            this.pbApplicationDate.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationDate.TabIndex = 113;
            this.pbApplicationDate.TabStop = false;
            // 
            // pbIRApplicationID
            // 
            this.pbIRApplicationID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbIRApplicationID.Location = new System.Drawing.Point(222, 37);
            this.pbIRApplicationID.Name = "pbIRApplicationID";
            this.pbIRApplicationID.Size = new System.Drawing.Size(32, 32);
            this.pbIRApplicationID.TabIndex = 92;
            this.pbIRApplicationID.TabStop = false;
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CreatedBy.Location = new System.Drawing.Point(546, 147);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(128, 24);
            this.CreatedBy.TabIndex = 15;
            this.CreatedBy.Text = "Created By:";
            // 
            // OldLicenseID
            // 
            this.OldLicenseID.AutoSize = true;
            this.OldLicenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.OldLicenseID.Location = new System.Drawing.Point(511, 96);
            this.OldLicenseID.Name = "OldLicenseID";
            this.OldLicenseID.Size = new System.Drawing.Size(163, 24);
            this.OldLicenseID.TabIndex = 13;
            this.OldLicenseID.Text = "Old License ID:";
            // 
            // ReplacedLicenseID
            // 
            this.ReplacedLicenseID.AutoSize = true;
            this.ReplacedLicenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ReplacedLicenseID.Location = new System.Drawing.Point(451, 45);
            this.ReplacedLicenseID.Name = "ReplacedLicenseID";
            this.ReplacedLicenseID.Size = new System.Drawing.Size(223, 24);
            this.ReplacedLicenseID.TabIndex = 12;
            this.ReplacedLicenseID.Text = "Replaced License ID:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblCreatedBy.Location = new System.Drawing.Point(735, 147);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(62, 24);
            this.lblCreatedBy.TabIndex = 10;
            this.lblCreatedBy.Text = "[????]";
            // 
            // lblOldLicenseID
            // 
            this.lblOldLicenseID.AutoSize = true;
            this.lblOldLicenseID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblOldLicenseID.Location = new System.Drawing.Point(735, 96);
            this.lblOldLicenseID.Name = "lblOldLicenseID";
            this.lblOldLicenseID.Size = new System.Drawing.Size(62, 24);
            this.lblOldLicenseID.TabIndex = 9;
            this.lblOldLicenseID.Text = "[????]";
            // 
            // lblReplacedLicenseID
            // 
            this.lblReplacedLicenseID.AutoSize = true;
            this.lblReplacedLicenseID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblReplacedLicenseID.Location = new System.Drawing.Point(735, 45);
            this.lblReplacedLicenseID.Name = "lblReplacedLicenseID";
            this.lblReplacedLicenseID.Size = new System.Drawing.Size(62, 24);
            this.lblReplacedLicenseID.TabIndex = 8;
            this.lblReplacedLicenseID.Text = "[????]";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblApplicationFees.Location = new System.Drawing.Point(265, 147);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(70, 24);
            this.lblApplicationFees.TabIndex = 7;
            this.lblApplicationFees.Text = "[$$$$]";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblApplicationDate.Location = new System.Drawing.Point(265, 96);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(114, 24);
            this.lblApplicationDate.TabIndex = 5;
            this.lblApplicationDate.Text = "[??/??/????]";
            // 
            // lblLRApplicationID
            // 
            this.lblLRApplicationID.AutoSize = true;
            this.lblLRApplicationID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblLRApplicationID.Location = new System.Drawing.Point(265, 45);
            this.lblLRApplicationID.Name = "lblLRApplicationID";
            this.lblLRApplicationID.Size = new System.Drawing.Size(62, 24);
            this.lblLRApplicationID.TabIndex = 4;
            this.lblLRApplicationID.Text = "[????]";
            // 
            // ApplicationFees
            // 
            this.ApplicationFees.AutoSize = true;
            this.ApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ApplicationFees.Location = new System.Drawing.Point(21, 147);
            this.ApplicationFees.Name = "ApplicationFees";
            this.ApplicationFees.Size = new System.Drawing.Size(183, 24);
            this.ApplicationFees.TabIndex = 3;
            this.ApplicationFees.Text = "Application Fees:";
            // 
            // ApplicationDate
            // 
            this.ApplicationDate.AutoSize = true;
            this.ApplicationDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ApplicationDate.Location = new System.Drawing.Point(21, 96);
            this.ApplicationDate.Name = "ApplicationDate";
            this.ApplicationDate.Size = new System.Drawing.Size(184, 24);
            this.ApplicationDate.TabIndex = 1;
            this.ApplicationDate.Text = "Application Date:";
            // 
            // LRApplicationID
            // 
            this.LRApplicationID.AutoSize = true;
            this.LRApplicationID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.LRApplicationID.Location = new System.Drawing.Point(6, 45);
            this.LRApplicationID.Name = "LRApplicationID";
            this.LRApplicationID.Size = new System.Drawing.Size(200, 24);
            this.LRApplicationID.TabIndex = 0;
            this.LRApplicationID.Text = "L.R.Application ID:";
            // 
            // gbReplacementFor
            // 
            this.gbReplacementFor.Controls.Add(this.rbLostLicense);
            this.gbReplacementFor.Controls.Add(this.rbDamagedLicense);
            this.gbReplacementFor.Font = new System.Drawing.Font("Tahoma", 10F);
            this.gbReplacementFor.Location = new System.Drawing.Point(492, 86);
            this.gbReplacementFor.Name = "gbReplacementFor";
            this.gbReplacementFor.Size = new System.Drawing.Size(317, 78);
            this.gbReplacementFor.TabIndex = 46;
            this.gbReplacementFor.TabStop = false;
            this.gbReplacementFor.Text = "Replacement For:";
            // 
            // rbLostLicense
            // 
            this.rbLostLicense.AutoSize = true;
            this.rbLostLicense.Location = new System.Drawing.Point(174, 36);
            this.rbLostLicense.Name = "rbLostLicense";
            this.rbLostLicense.Size = new System.Drawing.Size(122, 25);
            this.rbLostLicense.TabIndex = 1;
            this.rbLostLicense.TabStop = true;
            this.rbLostLicense.Text = "Lost License";
            this.rbLostLicense.UseVisualStyleBackColor = true;
            this.rbLostLicense.CheckedChanged += new System.EventHandler(this.rbLostLicense_CheckedChanged);
            // 
            // rbDamagedLicense
            // 
            this.rbDamagedLicense.AutoSize = true;
            this.rbDamagedLicense.Location = new System.Drawing.Point(6, 36);
            this.rbDamagedLicense.Name = "rbDamagedLicense";
            this.rbDamagedLicense.Size = new System.Drawing.Size(162, 25);
            this.rbDamagedLicense.TabIndex = 0;
            this.rbDamagedLicense.TabStop = true;
            this.rbDamagedLicense.Text = "Damaged License";
            this.rbDamagedLicense.UseVisualStyleBackColor = true;
            this.rbDamagedLicense.CheckedChanged += new System.EventHandler(this.rbDamagedLicense_CheckedChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTitle.Location = new System.Drawing.Point(215, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(539, 36);
            this.lblTitle.TabIndex = 47;
            this.lblTitle.Text = "Replacement for Damaged License";
            // 
            // frmReplaceLostOrDamagedLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(969, 845);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gbReplacementFor);
            this.Controls.Add(this.llShowNewLicensesInfo);
            this.Controls.Add(this.llShowLicensesHistory);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnIssueReplacement);
            this.Controls.Add(this.gbApplicationInfoforLicenseReplacement);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmReplaceLostOrDamagedLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Replacement for Damaged License";
            this.Load += new System.EventHandler(this.frmReplaceLostOrDamagedLicense_Load);
            this.gbApplicationInfoforLicenseReplacement.ResumeLayout(false);
            this.gbApplicationInfoforLicenseReplacement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOldLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbReplacedLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIRApplicationID)).EndInit();
            this.gbReplacementFor.ResumeLayout(false);
            this.gbReplacementFor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.LinkLabel llShowNewLicensesInfo;
        private System.Windows.Forms.LinkLabel llShowLicensesHistory;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnIssueReplacement;
        private System.Windows.Forms.GroupBox gbApplicationInfoforLicenseReplacement;
        private System.Windows.Forms.PictureBox pbOldLicenseID;
        private System.Windows.Forms.PictureBox pbCreatedBy;
        private System.Windows.Forms.PictureBox pbReplacedLicenseID;
        private System.Windows.Forms.PictureBox pbApplicationFees;
        private System.Windows.Forms.PictureBox pbApplicationDate;
        private System.Windows.Forms.PictureBox pbIRApplicationID;
        private System.Windows.Forms.Label CreatedBy;
        private System.Windows.Forms.Label OldLicenseID;
        private System.Windows.Forms.Label ReplacedLicenseID;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label lblReplacedLicenseID;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblLRApplicationID;
        private System.Windows.Forms.Label ApplicationFees;
        private System.Windows.Forms.Label ApplicationDate;
        private System.Windows.Forms.Label LRApplicationID;
        private System.Windows.Forms.GroupBox gbReplacementFor;
        private System.Windows.Forms.RadioButton rbLostLicense;
        private System.Windows.Forms.RadioButton rbDamagedLicense;
        private System.Windows.Forms.Label lblTitle;
    }
}