namespace DVLD.Applications.Renew_Local_License
{
    partial class frmRenewLocalDrivingLicenseApplication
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
            this.lblInternationalDrivingLicenseApplications = new System.Windows.Forms.Label();
            this.llShowNewLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRenew = new System.Windows.Forms.Button();
            this.gbApplicationNewLicenseInfo = new System.Windows.Forms.GroupBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.pbNotes = new System.Windows.Forms.PictureBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.pbTotalFees = new System.Windows.Forms.PictureBox();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.TotalFees = new System.Windows.Forms.Label();
            this.pbLicenseFees = new System.Windows.Forms.PictureBox();
            this.lblLicenseFees = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pbLocalLicenseID = new System.Windows.Forms.PictureBox();
            this.pbCreatedBy = new System.Windows.Forms.PictureBox();
            this.pbILLicenseID = new System.Windows.Forms.PictureBox();
            this.pbApplicationFees = new System.Windows.Forms.PictureBox();
            this.pbExpirationDate = new System.Windows.Forms.PictureBox();
            this.pbIsuueDate = new System.Windows.Forms.PictureBox();
            this.pbApplicationDate = new System.Windows.Forms.PictureBox();
            this.pbILApplicationID = new System.Windows.Forms.PictureBox();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.ExpirationDate = new System.Windows.Forms.Label();
            this.OldLicenseID = new System.Windows.Forms.Label();
            this.RenewedLicenseID = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.lblRenewedLicenseID = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblIsuueDate = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblRLApplicationID = new System.Windows.Forms.Label();
            this.ApplicationFees = new System.Windows.Forms.Label();
            this.IsuueDate = new System.Windows.Forms.Label();
            this.ApplicationDate = new System.Windows.Forms.Label();
            this.RLApplicationID = new System.Windows.Forms.Label();
            this.gbApplicationNewLicenseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbNotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLocalLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbILLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbExpirationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIsuueDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbILApplicationID)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(10, 77);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(954, 499);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            // 
            // lblInternationalDrivingLicenseApplications
            // 
            this.lblInternationalDrivingLicenseApplications.AutoSize = true;
            this.lblInternationalDrivingLicenseApplications.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInternationalDrivingLicenseApplications.ForeColor = System.Drawing.Color.Firebrick;
            this.lblInternationalDrivingLicenseApplications.Location = new System.Drawing.Point(279, 28);
            this.lblInternationalDrivingLicenseApplications.Name = "lblInternationalDrivingLicenseApplications";
            this.lblInternationalDrivingLicenseApplications.Size = new System.Drawing.Size(419, 36);
            this.lblInternationalDrivingLicenseApplications.TabIndex = 42;
            this.lblInternationalDrivingLicenseApplications.Text = "Renew License Application";
            // 
            // llShowNewLicensesInfo
            // 
            this.llShowNewLicensesInfo.AutoSize = true;
            this.llShowNewLicensesInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowNewLicensesInfo.Location = new System.Drawing.Point(254, 972);
            this.llShowNewLicensesInfo.Name = "llShowNewLicensesInfo";
            this.llShowNewLicensesInfo.Size = new System.Drawing.Size(225, 24);
            this.llShowNewLicensesInfo.TabIndex = 47;
            this.llShowNewLicensesInfo.TabStop = true;
            this.llShowNewLicensesInfo.Text = "Show New Licenses Info";
            this.llShowNewLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowNewLicensesInfo_LinkClicked);
            // 
            // llShowLicensesHistory
            // 
            this.llShowLicensesHistory.AutoSize = true;
            this.llShowLicensesHistory.Font = new System.Drawing.Font("Tahoma", 12F);
            this.llShowLicensesHistory.Location = new System.Drawing.Point(22, 972);
            this.llShowLicensesHistory.Name = "llShowLicensesHistory";
            this.llShowLicensesHistory.Size = new System.Drawing.Size(208, 24);
            this.llShowLicensesHistory.TabIndex = 46;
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
            this.btnClose.Location = new System.Drawing.Point(690, 966);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 45;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRenew
            // 
            this.btnRenew.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRenew.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnRenew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRenew.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRenew.Image = global::DVLD.Properties.Resources.Renew_Driving_License_322;
            this.btnRenew.Location = new System.Drawing.Point(826, 966);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new System.Drawing.Size(130, 38);
            this.btnRenew.TabIndex = 44;
            this.btnRenew.Text = "Renew";
            this.btnRenew.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRenew.UseVisualStyleBackColor = true;
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
            // 
            // gbApplicationNewLicenseInfo
            // 
            this.gbApplicationNewLicenseInfo.Controls.Add(this.txtNotes);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbNotes);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblNotes);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbTotalFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblTotalFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.TotalFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbLicenseFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblLicenseFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.label2);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbLocalLicenseID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbCreatedBy);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbILLicenseID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbApplicationFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbExpirationDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbIsuueDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbApplicationDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.pbILApplicationID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.CreatedBy);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.ExpirationDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.OldLicenseID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.RenewedLicenseID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblExpirationDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblCreatedBy);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblOldLicenseID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblRenewedLicenseID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblApplicationFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblIsuueDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblApplicationDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.lblRLApplicationID);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.ApplicationFees);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.IsuueDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.ApplicationDate);
            this.gbApplicationNewLicenseInfo.Controls.Add(this.RLApplicationID);
            this.gbApplicationNewLicenseInfo.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gbApplicationNewLicenseInfo.Location = new System.Drawing.Point(12, 582);
            this.gbApplicationNewLicenseInfo.Name = "gbApplicationNewLicenseInfo";
            this.gbApplicationNewLicenseInfo.Size = new System.Drawing.Size(942, 378);
            this.gbApplicationNewLicenseInfo.TabIndex = 43;
            this.gbApplicationNewLicenseInfo.TabStop = false;
            this.gbApplicationNewLicenseInfo.Text = "Application New License Info";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(273, 290);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(586, 66);
            this.txtNotes.TabIndex = 129;
            // 
            // pbNotes
            // 
            this.pbNotes.Image = global::DVLD.Properties.Resources.Notes_32;
            this.pbNotes.Location = new System.Drawing.Point(222, 292);
            this.pbNotes.Name = "pbNotes";
            this.pbNotes.Size = new System.Drawing.Size(32, 32);
            this.pbNotes.TabIndex = 128;
            this.pbNotes.TabStop = false;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotes.Location = new System.Drawing.Point(21, 295);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(74, 24);
            this.lblNotes.TabIndex = 127;
            this.lblNotes.Text = "Notes:";
            // 
            // pbTotalFees
            // 
            this.pbTotalFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbTotalFees.Location = new System.Drawing.Point(699, 241);
            this.pbTotalFees.Name = "pbTotalFees";
            this.pbTotalFees.Size = new System.Drawing.Size(32, 32);
            this.pbTotalFees.TabIndex = 126;
            this.pbTotalFees.TabStop = false;
            // 
            // lblTotalFees
            // 
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblTotalFees.Location = new System.Drawing.Point(745, 241);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Size = new System.Drawing.Size(70, 24);
            this.lblTotalFees.TabIndex = 125;
            this.lblTotalFees.Text = "[$$$$]";
            // 
            // TotalFees
            // 
            this.TotalFees.AutoSize = true;
            this.TotalFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.TotalFees.Location = new System.Drawing.Point(469, 241);
            this.TotalFees.Name = "TotalFees";
            this.TotalFees.Size = new System.Drawing.Size(119, 24);
            this.TotalFees.TabIndex = 124;
            this.TotalFees.Text = "Total Fees:";
            // 
            // pbLicenseFees
            // 
            this.pbLicenseFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbLicenseFees.Location = new System.Drawing.Point(223, 241);
            this.pbLicenseFees.Name = "pbLicenseFees";
            this.pbLicenseFees.Size = new System.Drawing.Size(32, 32);
            this.pbLicenseFees.TabIndex = 123;
            this.pbLicenseFees.TabStop = false;
            // 
            // lblLicenseFees
            // 
            this.lblLicenseFees.AutoSize = true;
            this.lblLicenseFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblLicenseFees.Location = new System.Drawing.Point(266, 241);
            this.lblLicenseFees.Name = "lblLicenseFees";
            this.lblLicenseFees.Size = new System.Drawing.Size(70, 24);
            this.lblLicenseFees.TabIndex = 122;
            this.lblLicenseFees.Text = "[$$$$]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(22, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 24);
            this.label2.TabIndex = 121;
            this.label2.Text = "License Fees:";
            // 
            // pbLocalLicenseID
            // 
            this.pbLocalLicenseID.Image = global::DVLD.Properties.Resources.LocalDriving_License;
            this.pbLocalLicenseID.Location = new System.Drawing.Point(699, 88);
            this.pbLocalLicenseID.Name = "pbLocalLicenseID";
            this.pbLocalLicenseID.Size = new System.Drawing.Size(32, 32);
            this.pbLocalLicenseID.TabIndex = 120;
            this.pbLocalLicenseID.TabStop = false;
            // 
            // pbCreatedBy
            // 
            this.pbCreatedBy.Image = global::DVLD.Properties.Resources.User_32__2;
            this.pbCreatedBy.Location = new System.Drawing.Point(699, 190);
            this.pbCreatedBy.Name = "pbCreatedBy";
            this.pbCreatedBy.Size = new System.Drawing.Size(32, 32);
            this.pbCreatedBy.TabIndex = 119;
            this.pbCreatedBy.TabStop = false;
            // 
            // pbILLicenseID
            // 
            this.pbILLicenseID.Image = global::DVLD.Properties.Resources.International_32;
            this.pbILLicenseID.Location = new System.Drawing.Point(699, 37);
            this.pbILLicenseID.Name = "pbILLicenseID";
            this.pbILLicenseID.Size = new System.Drawing.Size(32, 32);
            this.pbILLicenseID.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbILLicenseID.TabIndex = 117;
            this.pbILLicenseID.TabStop = false;
            // 
            // pbApplicationFees
            // 
            this.pbApplicationFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbApplicationFees.Location = new System.Drawing.Point(222, 190);
            this.pbApplicationFees.Name = "pbApplicationFees";
            this.pbApplicationFees.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationFees.TabIndex = 116;
            this.pbApplicationFees.TabStop = false;
            // 
            // pbExpirationDate
            // 
            this.pbExpirationDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbExpirationDate.Location = new System.Drawing.Point(699, 139);
            this.pbExpirationDate.Name = "pbExpirationDate";
            this.pbExpirationDate.Size = new System.Drawing.Size(32, 32);
            this.pbExpirationDate.TabIndex = 115;
            this.pbExpirationDate.TabStop = false;
            // 
            // pbIsuueDate
            // 
            this.pbIsuueDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbIsuueDate.Location = new System.Drawing.Point(222, 139);
            this.pbIsuueDate.Name = "pbIsuueDate";
            this.pbIsuueDate.Size = new System.Drawing.Size(32, 32);
            this.pbIsuueDate.TabIndex = 114;
            this.pbIsuueDate.TabStop = false;
            // 
            // pbApplicationDate
            // 
            this.pbApplicationDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbApplicationDate.Location = new System.Drawing.Point(222, 88);
            this.pbApplicationDate.Name = "pbApplicationDate";
            this.pbApplicationDate.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationDate.TabIndex = 113;
            this.pbApplicationDate.TabStop = false;
            // 
            // pbILApplicationID
            // 
            this.pbILApplicationID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbILApplicationID.Location = new System.Drawing.Point(222, 37);
            this.pbILApplicationID.Name = "pbILApplicationID";
            this.pbILApplicationID.Size = new System.Drawing.Size(32, 32);
            this.pbILApplicationID.TabIndex = 92;
            this.pbILApplicationID.TabStop = false;
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CreatedBy.Location = new System.Drawing.Point(469, 192);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(128, 24);
            this.CreatedBy.TabIndex = 15;
            this.CreatedBy.Text = "Created By:";
            // 
            // ExpirationDate
            // 
            this.ExpirationDate.AutoSize = true;
            this.ExpirationDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ExpirationDate.Location = new System.Drawing.Point(469, 143);
            this.ExpirationDate.Name = "ExpirationDate";
            this.ExpirationDate.Size = new System.Drawing.Size(173, 24);
            this.ExpirationDate.TabIndex = 14;
            this.ExpirationDate.Text = "Expiration Date:";
            // 
            // OldLicenseID
            // 
            this.OldLicenseID.AutoSize = true;
            this.OldLicenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.OldLicenseID.Location = new System.Drawing.Point(469, 94);
            this.OldLicenseID.Name = "OldLicenseID";
            this.OldLicenseID.Size = new System.Drawing.Size(163, 24);
            this.OldLicenseID.TabIndex = 13;
            this.OldLicenseID.Text = "Old License ID:";
            // 
            // RenewedLicenseID
            // 
            this.RenewedLicenseID.AutoSize = true;
            this.RenewedLicenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.RenewedLicenseID.Location = new System.Drawing.Point(469, 45);
            this.RenewedLicenseID.Name = "RenewedLicenseID";
            this.RenewedLicenseID.Size = new System.Drawing.Size(224, 24);
            this.RenewedLicenseID.TabIndex = 12;
            this.RenewedLicenseID.Text = "Renewed License ID:";
            // 
            // lblExpirationDate
            // 
            this.lblExpirationDate.AutoSize = true;
            this.lblExpirationDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblExpirationDate.Location = new System.Drawing.Point(745, 143);
            this.lblExpirationDate.Name = "lblExpirationDate";
            this.lblExpirationDate.Size = new System.Drawing.Size(114, 24);
            this.lblExpirationDate.TabIndex = 11;
            this.lblExpirationDate.Text = "[??/??/????]";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblCreatedBy.Location = new System.Drawing.Point(745, 192);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(62, 24);
            this.lblCreatedBy.TabIndex = 10;
            this.lblCreatedBy.Text = "[????]";
            // 
            // lblOldLicenseID
            // 
            this.lblOldLicenseID.AutoSize = true;
            this.lblOldLicenseID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblOldLicenseID.Location = new System.Drawing.Point(745, 94);
            this.lblOldLicenseID.Name = "lblOldLicenseID";
            this.lblOldLicenseID.Size = new System.Drawing.Size(62, 24);
            this.lblOldLicenseID.TabIndex = 9;
            this.lblOldLicenseID.Text = "[????]";
            // 
            // lblRenewedLicenseID
            // 
            this.lblRenewedLicenseID.AutoSize = true;
            this.lblRenewedLicenseID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblRenewedLicenseID.Location = new System.Drawing.Point(745, 45);
            this.lblRenewedLicenseID.Name = "lblRenewedLicenseID";
            this.lblRenewedLicenseID.Size = new System.Drawing.Size(62, 24);
            this.lblRenewedLicenseID.TabIndex = 8;
            this.lblRenewedLicenseID.Text = "[????]";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblApplicationFees.Location = new System.Drawing.Point(265, 192);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(70, 24);
            this.lblApplicationFees.TabIndex = 7;
            this.lblApplicationFees.Text = "[$$$$]";
            // 
            // lblIsuueDate
            // 
            this.lblIsuueDate.AutoSize = true;
            this.lblIsuueDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblIsuueDate.Location = new System.Drawing.Point(265, 143);
            this.lblIsuueDate.Name = "lblIsuueDate";
            this.lblIsuueDate.Size = new System.Drawing.Size(114, 24);
            this.lblIsuueDate.TabIndex = 6;
            this.lblIsuueDate.Text = "[??/??/????]";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblApplicationDate.Location = new System.Drawing.Point(265, 94);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(114, 24);
            this.lblApplicationDate.TabIndex = 5;
            this.lblApplicationDate.Text = "[??/??/????]";
            // 
            // lblRLApplicationID
            // 
            this.lblRLApplicationID.AutoSize = true;
            this.lblRLApplicationID.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblRLApplicationID.Location = new System.Drawing.Point(265, 45);
            this.lblRLApplicationID.Name = "lblRLApplicationID";
            this.lblRLApplicationID.Size = new System.Drawing.Size(62, 24);
            this.lblRLApplicationID.TabIndex = 4;
            this.lblRLApplicationID.Text = "[????]";
            // 
            // ApplicationFees
            // 
            this.ApplicationFees.AutoSize = true;
            this.ApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ApplicationFees.Location = new System.Drawing.Point(21, 195);
            this.ApplicationFees.Name = "ApplicationFees";
            this.ApplicationFees.Size = new System.Drawing.Size(183, 24);
            this.ApplicationFees.TabIndex = 3;
            this.ApplicationFees.Text = "Application Fees:";
            // 
            // IsuueDate
            // 
            this.IsuueDate.AutoSize = true;
            this.IsuueDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.IsuueDate.Location = new System.Drawing.Point(21, 145);
            this.IsuueDate.Name = "IsuueDate";
            this.IsuueDate.Size = new System.Drawing.Size(128, 24);
            this.IsuueDate.TabIndex = 2;
            this.IsuueDate.Text = "Isuue Date:";
            // 
            // ApplicationDate
            // 
            this.ApplicationDate.AutoSize = true;
            this.ApplicationDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ApplicationDate.Location = new System.Drawing.Point(21, 95);
            this.ApplicationDate.Name = "ApplicationDate";
            this.ApplicationDate.Size = new System.Drawing.Size(184, 24);
            this.ApplicationDate.TabIndex = 1;
            this.ApplicationDate.Text = "Application Date:";
            // 
            // RLApplicationID
            // 
            this.RLApplicationID.AutoSize = true;
            this.RLApplicationID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.RLApplicationID.Location = new System.Drawing.Point(21, 45);
            this.RLApplicationID.Name = "RLApplicationID";
            this.RLApplicationID.Size = new System.Drawing.Size(200, 24);
            this.RLApplicationID.TabIndex = 0;
            this.RLApplicationID.Text = "R.L.Application ID:";
            // 
            // frmRenewLocalDrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(976, 1022);
            this.Controls.Add(this.llShowNewLicensesInfo);
            this.Controls.Add(this.llShowLicensesHistory);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRenew);
            this.Controls.Add(this.gbApplicationNewLicenseInfo);
            this.Controls.Add(this.lblInternationalDrivingLicenseApplications);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmRenewLocalDrivingLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Renew Local Driving LicenseApplication";
            this.Load += new System.EventHandler(this.frmRenewLocalDrivingLicenseApplication_Load);
            this.gbApplicationNewLicenseInfo.ResumeLayout(false);
            this.gbApplicationNewLicenseInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbNotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLocalLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbILLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbExpirationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIsuueDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbILApplicationID)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.Label lblInternationalDrivingLicenseApplications;
        private System.Windows.Forms.LinkLabel llShowNewLicensesInfo;
        private System.Windows.Forms.LinkLabel llShowLicensesHistory;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnRenew;
        private System.Windows.Forms.GroupBox gbApplicationNewLicenseInfo;
        private System.Windows.Forms.PictureBox pbLocalLicenseID;
        private System.Windows.Forms.PictureBox pbCreatedBy;
        private System.Windows.Forms.PictureBox pbILLicenseID;
        private System.Windows.Forms.PictureBox pbApplicationFees;
        private System.Windows.Forms.PictureBox pbExpirationDate;
        private System.Windows.Forms.PictureBox pbIsuueDate;
        private System.Windows.Forms.PictureBox pbApplicationDate;
        private System.Windows.Forms.PictureBox pbILApplicationID;
        private System.Windows.Forms.Label CreatedBy;
        private System.Windows.Forms.Label ExpirationDate;
        private System.Windows.Forms.Label OldLicenseID;
        private System.Windows.Forms.Label RenewedLicenseID;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label lblRenewedLicenseID;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblIsuueDate;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblRLApplicationID;
        private System.Windows.Forms.Label ApplicationFees;
        private System.Windows.Forms.Label IsuueDate;
        private System.Windows.Forms.Label ApplicationDate;
        private System.Windows.Forms.Label RLApplicationID;
        private System.Windows.Forms.PictureBox pbLicenseFees;
        private System.Windows.Forms.Label lblLicenseFees;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pbTotalFees;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label TotalFees;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.PictureBox pbNotes;
        private System.Windows.Forms.Label lblNotes;
    }
}