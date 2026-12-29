namespace DVLD.Licenses.Detain_License
{
    partial class frmDetainLicenseApplication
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
            this.components = new System.ComponentModel.Container();
            this.llShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbDetainInfo = new System.Windows.Forms.GroupBox();
            this.txtFineFees = new System.Windows.Forms.TextBox();
            this.pbLicenseID = new System.Windows.Forms.PictureBox();
            this.pbCreatedBy = new System.Windows.Forms.PictureBox();
            this.pbFineFees = new System.Windows.Forms.PictureBox();
            this.pbDetainDate = new System.Windows.Forms.PictureBox();
            this.pbDetainID = new System.Windows.Forms.PictureBox();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.licenseID = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblDetainDate = new System.Windows.Forms.Label();
            this.lblDetainID = new System.Windows.Forms.Label();
            this.FineFees = new System.Windows.Forms.Label();
            this.DetainDate = new System.Windows.Forms.Label();
            this.DetainID = new System.Windows.Forms.Label();
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDetain = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbDetainInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFineFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // llShowLicensesInfo
            // 
            this.llShowLicensesInfo.AutoSize = true;
            this.llShowLicensesInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowLicensesInfo.Location = new System.Drawing.Point(246, 804);
            this.llShowLicensesInfo.Name = "llShowLicensesInfo";
            this.llShowLicensesInfo.Size = new System.Drawing.Size(180, 24);
            this.llShowLicensesInfo.TabIndex = 51;
            this.llShowLicensesInfo.TabStop = true;
            this.llShowLicensesInfo.Text = "Show Licenses Info";
            this.llShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicensesInfo_LinkClicked);
            // 
            // llShowLicensesHistory
            // 
            this.llShowLicensesHistory.AutoSize = true;
            this.llShowLicensesHistory.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowLicensesHistory.Location = new System.Drawing.Point(13, 804);
            this.llShowLicensesHistory.Name = "llShowLicensesHistory";
            this.llShowLicensesHistory.Size = new System.Drawing.Size(208, 24);
            this.llShowLicensesHistory.TabIndex = 50;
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
            this.btnClose.Location = new System.Drawing.Point(683, 798);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 49;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gbDetainInfo
            // 
            this.gbDetainInfo.Controls.Add(this.txtFineFees);
            this.gbDetainInfo.Controls.Add(this.pbLicenseID);
            this.gbDetainInfo.Controls.Add(this.pbCreatedBy);
            this.gbDetainInfo.Controls.Add(this.pbFineFees);
            this.gbDetainInfo.Controls.Add(this.pbDetainDate);
            this.gbDetainInfo.Controls.Add(this.pbDetainID);
            this.gbDetainInfo.Controls.Add(this.CreatedBy);
            this.gbDetainInfo.Controls.Add(this.licenseID);
            this.gbDetainInfo.Controls.Add(this.lblCreatedBy);
            this.gbDetainInfo.Controls.Add(this.lblLicenseID);
            this.gbDetainInfo.Controls.Add(this.lblDetainDate);
            this.gbDetainInfo.Controls.Add(this.lblDetainID);
            this.gbDetainInfo.Controls.Add(this.FineFees);
            this.gbDetainInfo.Controls.Add(this.DetainDate);
            this.gbDetainInfo.Controls.Add(this.DetainID);
            this.gbDetainInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gbDetainInfo.Location = new System.Drawing.Point(7, 593);
            this.gbDetainInfo.Name = "gbDetainInfo";
            this.gbDetainInfo.Size = new System.Drawing.Size(942, 193);
            this.gbDetainInfo.TabIndex = 47;
            this.gbDetainInfo.TabStop = false;
            this.gbDetainInfo.Text = "Detain Info";
            // 
            // txtFineFees
            // 
            this.txtFineFees.Location = new System.Drawing.Point(229, 147);
            this.txtFineFees.Name = "txtFineFees";
            this.txtFineFees.Size = new System.Drawing.Size(110, 32);
            this.txtFineFees.TabIndex = 121;
            this.txtFineFees.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFineFees_KeyPress);
            this.txtFineFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtFineFees_Validating);
            // 
            // pbLicenseID
            // 
            this.pbLicenseID.Image = global::DVLD.Properties.Resources.LocalDriving_License;
            this.pbLicenseID.Location = new System.Drawing.Point(689, 41);
            this.pbLicenseID.Name = "pbLicenseID";
            this.pbLicenseID.Size = new System.Drawing.Size(32, 32);
            this.pbLicenseID.TabIndex = 120;
            this.pbLicenseID.TabStop = false;
            // 
            // pbCreatedBy
            // 
            this.pbCreatedBy.Image = global::DVLD.Properties.Resources.User_32__2;
            this.pbCreatedBy.Location = new System.Drawing.Point(689, 96);
            this.pbCreatedBy.Name = "pbCreatedBy";
            this.pbCreatedBy.Size = new System.Drawing.Size(32, 32);
            this.pbCreatedBy.TabIndex = 119;
            this.pbCreatedBy.TabStop = false;
            // 
            // pbFineFees
            // 
            this.pbFineFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbFineFees.Location = new System.Drawing.Point(182, 147);
            this.pbFineFees.Name = "pbFineFees";
            this.pbFineFees.Size = new System.Drawing.Size(32, 32);
            this.pbFineFees.TabIndex = 116;
            this.pbFineFees.TabStop = false;
            // 
            // pbDetainDate
            // 
            this.pbDetainDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbDetainDate.Location = new System.Drawing.Point(182, 92);
            this.pbDetainDate.Name = "pbDetainDate";
            this.pbDetainDate.Size = new System.Drawing.Size(32, 32);
            this.pbDetainDate.TabIndex = 113;
            this.pbDetainDate.TabStop = false;
            // 
            // pbDetainID
            // 
            this.pbDetainID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbDetainID.Location = new System.Drawing.Point(182, 37);
            this.pbDetainID.Name = "pbDetainID";
            this.pbDetainID.Size = new System.Drawing.Size(32, 32);
            this.pbDetainID.TabIndex = 92;
            this.pbDetainID.TabStop = false;
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CreatedBy.Location = new System.Drawing.Point(546, 96);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(128, 24);
            this.CreatedBy.TabIndex = 15;
            this.CreatedBy.Text = "Created By:";
            // 
            // licenseID
            // 
            this.licenseID.AutoSize = true;
            this.licenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.licenseID.Location = new System.Drawing.Point(546, 45);
            this.licenseID.Name = "licenseID";
            this.licenseID.Size = new System.Drawing.Size(123, 24);
            this.licenseID.TabIndex = 13;
            this.licenseID.Text = "License ID:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblCreatedBy.Location = new System.Drawing.Point(735, 96);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(62, 24);
            this.lblCreatedBy.TabIndex = 10;
            this.lblCreatedBy.Text = "[????]";
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.AutoSize = true;
            this.lblLicenseID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblLicenseID.Location = new System.Drawing.Point(735, 45);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(62, 24);
            this.lblLicenseID.TabIndex = 9;
            this.lblLicenseID.Text = "[????]";
            // 
            // lblDetainDate
            // 
            this.lblDetainDate.AutoSize = true;
            this.lblDetainDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblDetainDate.Location = new System.Drawing.Point(225, 96);
            this.lblDetainDate.Name = "lblDetainDate";
            this.lblDetainDate.Size = new System.Drawing.Size(114, 24);
            this.lblDetainDate.TabIndex = 5;
            this.lblDetainDate.Text = "[??/??/????]";
            // 
            // lblDetainID
            // 
            this.lblDetainID.AutoSize = true;
            this.lblDetainID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblDetainID.Location = new System.Drawing.Point(225, 45);
            this.lblDetainID.Name = "lblDetainID";
            this.lblDetainID.Size = new System.Drawing.Size(62, 24);
            this.lblDetainID.TabIndex = 4;
            this.lblDetainID.Text = "[????]";
            // 
            // FineFees
            // 
            this.FineFees.AutoSize = true;
            this.FineFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.FineFees.Location = new System.Drawing.Point(21, 147);
            this.FineFees.Name = "FineFees";
            this.FineFees.Size = new System.Drawing.Size(112, 24);
            this.FineFees.TabIndex = 3;
            this.FineFees.Text = "Fine Fees:";
            // 
            // DetainDate
            // 
            this.DetainDate.AutoSize = true;
            this.DetainDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.DetainDate.Location = new System.Drawing.Point(21, 96);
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
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(7, 79);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(945, 508);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 46;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTitle.Location = new System.Drawing.Point(344, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(276, 42);
            this.lblTitle.TabIndex = 52;
            this.lblTitle.Text = "Detain License";
            // 
            // btnDetain
            // 
            this.btnDetain.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnDetain.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnDetain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetain.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetain.Image = global::DVLD.Properties.Resources.International_321;
            this.btnDetain.Location = new System.Drawing.Point(819, 798);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(130, 38);
            this.btnDetain.TabIndex = 53;
            this.btnDetain.Text = "Detain";
            this.btnDetain.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDetain.UseVisualStyleBackColor = true;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmDetainLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(964, 845);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.llShowLicensesInfo);
            this.Controls.Add(this.llShowLicensesHistory);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbDetainInfo);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmDetainLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detain License";
            this.Load += new System.EventHandler(this.frmDetainLicenseApplication_Load);
            this.gbDetainInfo.ResumeLayout(false);
            this.gbDetainInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFineFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetainID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label licenseID;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblDetainDate;
        private System.Windows.Forms.Label lblDetainID;
        private System.Windows.Forms.Label FineFees;
        private System.Windows.Forms.Label DetainDate;
        private System.Windows.Forms.Label DetainID;
        private Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.TextBox txtFineFees;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}