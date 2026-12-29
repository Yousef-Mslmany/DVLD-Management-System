namespace DVLD.Applications.Local_Driving_License
{
    partial class frmAddUpdateLocalDrivingLicenseApplication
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
            this.lblAddEditLocalDLApplication = new System.Windows.Forms.Label();
            this.tcNewLocalDLApplication = new System.Windows.Forms.TabControl();
            this.tpPersonalInfo = new System.Windows.Forms.TabPage();
            this.ctrlPersonCardWithFilter1 = new DVLD.People.ctrlPersonCardWithFilter();
            this.btnNext = new System.Windows.Forms.Button();
            this.tpApplicationInfo = new System.Windows.Forms.TabPage();
            this.cbLicenseClass = new System.Windows.Forms.ComboBox();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblDLApplicationID = new System.Windows.Forms.Label();
            this.pbCreatedBy = new System.Windows.Forms.PictureBox();
            this.pbApplicationFees = new System.Windows.Forms.PictureBox();
            this.pbLicenseCalss = new System.Windows.Forms.PictureBox();
            this.pbApplicationDate = new System.Windows.Forms.PictureBox();
            this.pbDLApplicationID = new System.Windows.Forms.PictureBox();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.ApplicationFees = new System.Windows.Forms.Label();
            this.LicenseClass = new System.Windows.Forms.Label();
            this.ApplicationDate = new System.Windows.Forms.Label();
            this.DLApplicationID = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tcNewLocalDLApplication.SuspendLayout();
            this.tpPersonalInfo.SuspendLayout();
            this.tpApplicationInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseCalss)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDLApplicationID)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAddEditLocalDLApplication
            // 
            this.lblAddEditLocalDLApplication.AutoSize = true;
            this.lblAddEditLocalDLApplication.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddEditLocalDLApplication.ForeColor = System.Drawing.Color.Firebrick;
            this.lblAddEditLocalDLApplication.Location = new System.Drawing.Point(200, 51);
            this.lblAddEditLocalDLApplication.Name = "lblAddEditLocalDLApplication";
            this.lblAddEditLocalDLApplication.Size = new System.Drawing.Size(589, 36);
            this.lblAddEditLocalDLApplication.TabIndex = 30;
            this.lblAddEditLocalDLApplication.Text = "New Local Driving License Application";
            // 
            // tcNewLocalDLApplication
            // 
            this.tcNewLocalDLApplication.Controls.Add(this.tpPersonalInfo);
            this.tcNewLocalDLApplication.Controls.Add(this.tpApplicationInfo);
            this.tcNewLocalDLApplication.Location = new System.Drawing.Point(12, 110);
            this.tcNewLocalDLApplication.Name = "tcNewLocalDLApplication";
            this.tcNewLocalDLApplication.SelectedIndex = 0;
            this.tcNewLocalDLApplication.Size = new System.Drawing.Size(963, 518);
            this.tcNewLocalDLApplication.TabIndex = 32;
            // 
            // tpPersonalInfo
            // 
            this.tpPersonalInfo.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tpPersonalInfo.Controls.Add(this.btnNext);
            this.tpPersonalInfo.Location = new System.Drawing.Point(4, 25);
            this.tpPersonalInfo.Name = "tpPersonalInfo";
            this.tpPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpPersonalInfo.Size = new System.Drawing.Size(955, 489);
            this.tpPersonalInfo.TabIndex = 0;
            this.tpPersonalInfo.Text = "Personal Info.";
            this.tpPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctrlPersonCardWithFilter1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(6, 6);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.ShowAddPerson = true;
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(943, 398);
            this.ctrlPersonCardWithFilter1.TabIndex = 34;
            // 
            // btnNext
            // 
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnNext.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Image = global::DVLD.Properties.Resources.Next_32;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.Location = new System.Drawing.Point(816, 410);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(122, 42);
            this.btnNext.TabIndex = 33;
            this.btnNext.Text = "Next";
            this.btnNext.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tpApplicationInfo
            // 
            this.tpApplicationInfo.Controls.Add(this.cbLicenseClass);
            this.tpApplicationInfo.Controls.Add(this.lblCreatedBy);
            this.tpApplicationInfo.Controls.Add(this.lblApplicationFees);
            this.tpApplicationInfo.Controls.Add(this.lblApplicationDate);
            this.tpApplicationInfo.Controls.Add(this.lblDLApplicationID);
            this.tpApplicationInfo.Controls.Add(this.pbCreatedBy);
            this.tpApplicationInfo.Controls.Add(this.pbApplicationFees);
            this.tpApplicationInfo.Controls.Add(this.pbLicenseCalss);
            this.tpApplicationInfo.Controls.Add(this.pbApplicationDate);
            this.tpApplicationInfo.Controls.Add(this.pbDLApplicationID);
            this.tpApplicationInfo.Controls.Add(this.CreatedBy);
            this.tpApplicationInfo.Controls.Add(this.ApplicationFees);
            this.tpApplicationInfo.Controls.Add(this.LicenseClass);
            this.tpApplicationInfo.Controls.Add(this.ApplicationDate);
            this.tpApplicationInfo.Controls.Add(this.DLApplicationID);
            this.tpApplicationInfo.Location = new System.Drawing.Point(4, 25);
            this.tpApplicationInfo.Name = "tpApplicationInfo";
            this.tpApplicationInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpApplicationInfo.Size = new System.Drawing.Size(955, 489);
            this.tpApplicationInfo.TabIndex = 1;
            this.tpApplicationInfo.Text = "Application Info.";
            this.tpApplicationInfo.UseVisualStyleBackColor = true;
            // 
            // cbLicenseClass
            // 
            this.cbLicenseClass.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cbLicenseClass.FormattingEnabled = true;
            this.cbLicenseClass.Location = new System.Drawing.Point(366, 210);
            this.cbLicenseClass.Name = "cbLicenseClass";
            this.cbLicenseClass.Size = new System.Drawing.Size(283, 29);
            this.cbLicenseClass.TabIndex = 48;
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedBy.Location = new System.Drawing.Point(362, 339);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(61, 24);
            this.lblCreatedBy.TabIndex = 47;
            this.lblCreatedBy.Text = "[???]";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationFees.Location = new System.Drawing.Point(362, 277);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(61, 24);
            this.lblApplicationFees.TabIndex = 46;
            this.lblApplicationFees.Text = "[???]";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationDate.Location = new System.Drawing.Point(362, 148);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(61, 24);
            this.lblApplicationDate.TabIndex = 45;
            this.lblApplicationDate.Text = "[???]";
            // 
            // lblDLApplicationID
            // 
            this.lblDLApplicationID.AutoSize = true;
            this.lblDLApplicationID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDLApplicationID.Location = new System.Drawing.Point(362, 86);
            this.lblDLApplicationID.Name = "lblDLApplicationID";
            this.lblDLApplicationID.Size = new System.Drawing.Size(61, 24);
            this.lblDLApplicationID.TabIndex = 44;
            this.lblDLApplicationID.Text = "[???]";
            // 
            // pbCreatedBy
            // 
            this.pbCreatedBy.Image = global::DVLD.Properties.Resources.User_32__2;
            this.pbCreatedBy.Location = new System.Drawing.Point(300, 337);
            this.pbCreatedBy.Name = "pbCreatedBy";
            this.pbCreatedBy.Size = new System.Drawing.Size(31, 29);
            this.pbCreatedBy.TabIndex = 43;
            this.pbCreatedBy.TabStop = false;
            // 
            // pbApplicationFees
            // 
            this.pbApplicationFees.Image = global::DVLD.Properties.Resources.money_32;
            this.pbApplicationFees.Location = new System.Drawing.Point(300, 273);
            this.pbApplicationFees.Name = "pbApplicationFees";
            this.pbApplicationFees.Size = new System.Drawing.Size(31, 29);
            this.pbApplicationFees.TabIndex = 42;
            this.pbApplicationFees.TabStop = false;
            // 
            // pbLicenseCalss
            // 
            this.pbLicenseCalss.Image = global::DVLD.Properties.Resources.Renew_Driving_License_32;
            this.pbLicenseCalss.Location = new System.Drawing.Point(300, 209);
            this.pbLicenseCalss.Name = "pbLicenseCalss";
            this.pbLicenseCalss.Size = new System.Drawing.Size(31, 29);
            this.pbLicenseCalss.TabIndex = 41;
            this.pbLicenseCalss.TabStop = false;
            // 
            // pbApplicationDate
            // 
            this.pbApplicationDate.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pbApplicationDate.Location = new System.Drawing.Point(300, 145);
            this.pbApplicationDate.Name = "pbApplicationDate";
            this.pbApplicationDate.Size = new System.Drawing.Size(31, 29);
            this.pbApplicationDate.TabIndex = 40;
            this.pbApplicationDate.TabStop = false;
            // 
            // pbDLApplicationID
            // 
            this.pbDLApplicationID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbDLApplicationID.Location = new System.Drawing.Point(300, 81);
            this.pbDLApplicationID.Name = "pbDLApplicationID";
            this.pbDLApplicationID.Size = new System.Drawing.Size(31, 29);
            this.pbDLApplicationID.TabIndex = 39;
            this.pbDLApplicationID.TabStop = false;
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CreatedBy.Location = new System.Drawing.Point(148, 338);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(128, 24);
            this.CreatedBy.TabIndex = 22;
            this.CreatedBy.Text = "Created By:";
            // 
            // ApplicationFees
            // 
            this.ApplicationFees.AutoSize = true;
            this.ApplicationFees.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApplicationFees.Location = new System.Drawing.Point(93, 275);
            this.ApplicationFees.Name = "ApplicationFees";
            this.ApplicationFees.Size = new System.Drawing.Size(183, 24);
            this.ApplicationFees.TabIndex = 21;
            this.ApplicationFees.Text = "Application Fees:";
            // 
            // LicenseClass
            // 
            this.LicenseClass.AutoSize = true;
            this.LicenseClass.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LicenseClass.Location = new System.Drawing.Point(127, 212);
            this.LicenseClass.Name = "LicenseClass";
            this.LicenseClass.Size = new System.Drawing.Size(149, 24);
            this.LicenseClass.TabIndex = 20;
            this.LicenseClass.Text = "License Class:";
            // 
            // ApplicationDate
            // 
            this.ApplicationDate.AutoSize = true;
            this.ApplicationDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApplicationDate.Location = new System.Drawing.Point(92, 149);
            this.ApplicationDate.Name = "ApplicationDate";
            this.ApplicationDate.Size = new System.Drawing.Size(184, 24);
            this.ApplicationDate.TabIndex = 19;
            this.ApplicationDate.Text = "Application Date:";
            // 
            // DLApplicationID
            // 
            this.DLApplicationID.AutoSize = true;
            this.DLApplicationID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DLApplicationID.Location = new System.Drawing.Point(76, 86);
            this.DLApplicationID.Name = "DLApplicationID";
            this.DLApplicationID.Size = new System.Drawing.Size(200, 24);
            this.DLApplicationID.TabIndex = 18;
            this.DLApplicationID.Text = "D.L.Application ID:";
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::DVLD.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(849, 634);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(122, 42);
            this.btnSave.TabIndex = 34;
            this.btnSave.Text = "Save";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(721, 634);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(122, 42);
            this.btnClose.TabIndex = 33;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmAddUpdateLocalDrivingLicenseApplication
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(989, 709);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tcNewLocalDLApplication);
            this.Controls.Add(this.lblAddEditLocalDLApplication);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmAddUpdateLocalDrivingLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add/Edit Local Driving License Application";
            this.Activated += new System.EventHandler(this.frmAddUpdateLocalDrivingLicenseApplication_Activated);
            this.Load += new System.EventHandler(this.frmAddUpdateLocalDrivingLicenseApplication_Load);
            this.tcNewLocalDLApplication.ResumeLayout(false);
            this.tpPersonalInfo.ResumeLayout(false);
            this.tpApplicationInfo.ResumeLayout(false);
            this.tpApplicationInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseCalss)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDLApplicationID)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAddEditLocalDLApplication;
        private System.Windows.Forms.TabControl tcNewLocalDLApplication;
        private System.Windows.Forms.TabPage tpPersonalInfo;
        private System.Windows.Forms.TabPage tpApplicationInfo;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label DLApplicationID;
        private System.Windows.Forms.Label ApplicationFees;
        private System.Windows.Forms.Label LicenseClass;
        private System.Windows.Forms.Label ApplicationDate;
        private System.Windows.Forms.Label CreatedBy;
        private System.Windows.Forms.PictureBox pbCreatedBy;
        private System.Windows.Forms.PictureBox pbApplicationFees;
        private System.Windows.Forms.PictureBox pbLicenseCalss;
        private System.Windows.Forms.PictureBox pbApplicationDate;
        private System.Windows.Forms.PictureBox pbDLApplicationID;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblDLApplicationID;
        private System.Windows.Forms.ComboBox cbLicenseClass;
        private People.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
    }
}