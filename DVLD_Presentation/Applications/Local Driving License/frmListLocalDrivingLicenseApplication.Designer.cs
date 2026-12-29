namespace DVLD.Applications.Local_Driving_License
{
    partial class frmListLocalDrivingLicenseApplication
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
            this.LableLocalDrivingLicenseApplications = new System.Windows.Forms.Label();
            this.lblLocalDrivingLicenseApplications = new System.Windows.Forms.Label();
            this.dgvListLDLApplications = new System.Windows.Forms.DataGridView();
            this.cmsEditOnApplication = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showApplicationDetialsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.EditApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CancelApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.SechduleTestsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleViToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleWrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.IssueDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowLicensetoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowPersonLicenseHistorytoolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNumberOfRecord = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.txtSearchLDLApplication = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddNewLDLApplication = new System.Windows.Forms.Button();
            this.pbLocalDLApplication = new System.Windows.Forms.PictureBox();
            this.pbManageLDLApplication = new System.Windows.Forms.PictureBox();
            this.btnClose1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListLDLApplications)).BeginInit();
            this.cmsEditOnApplication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLocalDLApplication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageLDLApplication)).BeginInit();
            this.SuspendLayout();
            // 
            // LableLocalDrivingLicenseApplications
            // 
            this.LableLocalDrivingLicenseApplications.AutoSize = true;
            this.LableLocalDrivingLicenseApplications.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LableLocalDrivingLicenseApplications.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LableLocalDrivingLicenseApplications.Location = new System.Drawing.Point(1, 2);
            this.LableLocalDrivingLicenseApplications.Name = "LableLocalDrivingLicenseApplications";
            this.LableLocalDrivingLicenseApplications.Size = new System.Drawing.Size(219, 18);
            this.LableLocalDrivingLicenseApplications.TabIndex = 27;
            this.LableLocalDrivingLicenseApplications.Text = "Local Driving License Applications";
            // 
            // lblLocalDrivingLicenseApplications
            // 
            this.lblLocalDrivingLicenseApplications.AutoSize = true;
            this.lblLocalDrivingLicenseApplications.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalDrivingLicenseApplications.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLocalDrivingLicenseApplications.Location = new System.Drawing.Point(413, 258);
            this.lblLocalDrivingLicenseApplications.Name = "lblLocalDrivingLicenseApplications";
            this.lblLocalDrivingLicenseApplications.Size = new System.Drawing.Size(472, 33);
            this.lblLocalDrivingLicenseApplications.TabIndex = 30;
            this.lblLocalDrivingLicenseApplications.Text = "Local Driving License Applications";
            // 
            // dgvListLDLApplications
            // 
            this.dgvListLDLApplications.AllowUserToAddRows = false;
            this.dgvListLDLApplications.AllowUserToDeleteRows = false;
            this.dgvListLDLApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvListLDLApplications.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvListLDLApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListLDLApplications.ContextMenuStrip = this.cmsEditOnApplication;
            this.dgvListLDLApplications.Location = new System.Drawing.Point(12, 388);
            this.dgvListLDLApplications.Name = "dgvListLDLApplications";
            this.dgvListLDLApplications.ReadOnly = true;
            this.dgvListLDLApplications.RowHeadersWidth = 51;
            this.dgvListLDLApplications.RowTemplate.Height = 26;
            this.dgvListLDLApplications.Size = new System.Drawing.Size(1270, 325);
            this.dgvListLDLApplications.TabIndex = 39;
            this.dgvListLDLApplications.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvListLDLApplications_CellMouseDown);
            // 
            // cmsEditOnApplication
            // 
            this.cmsEditOnApplication.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsEditOnApplication.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.cmsEditOnApplication.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showApplicationDetialsToolStripMenuItem,
            this.toolStripSeparator1,
            this.EditApplicationToolStripMenuItem,
            this.DeleteApplicationToolStripMenuItem,
            this.CancelApplicationToolStripMenuItem,
            this.toolStripSeparator2,
            this.SechduleTestsToolStripMenuItem,
            this.toolStripSeparator3,
            this.IssueDrivingLicenseToolStripMenuItem,
            this.toolStripSeparator4,
            this.ShowLicensetoolStripMenuItem1,
            this.toolStripSeparator5,
            this.ShowPersonLicenseHistorytoolStripMenuItem2});
            this.cmsEditOnApplication.Name = "cmsEditOnPerson";
            this.cmsEditOnApplication.Size = new System.Drawing.Size(342, 366);
            this.cmsEditOnApplication.Opening += new System.ComponentModel.CancelEventHandler(this.cmsEditOnApplication_Opening);
            // 
            // showApplicationDetialsToolStripMenuItem
            // 
            this.showApplicationDetialsToolStripMenuItem.Image = global::DVLD.Properties.Resources.PersonDetails_32;
            this.showApplicationDetialsToolStripMenuItem.Name = "showApplicationDetialsToolStripMenuItem";
            this.showApplicationDetialsToolStripMenuItem.Size = new System.Drawing.Size(341, 38);
            this.showApplicationDetialsToolStripMenuItem.Text = "Show Application Detials";
            this.showApplicationDetialsToolStripMenuItem.Click += new System.EventHandler(this.showApplicationDetialsToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(338, 6);
            // 
            // EditApplicationToolStripMenuItem
            // 
            this.EditApplicationToolStripMenuItem.Image = global::DVLD.Properties.Resources.edit_32;
            this.EditApplicationToolStripMenuItem.Name = "EditApplicationToolStripMenuItem";
            this.EditApplicationToolStripMenuItem.Size = new System.Drawing.Size(341, 38);
            this.EditApplicationToolStripMenuItem.Text = "Edit Application";
            this.EditApplicationToolStripMenuItem.Click += new System.EventHandler(this.EditApplicationToolStripMenuItem_Click);
            // 
            // DeleteApplicationToolStripMenuItem
            // 
            this.DeleteApplicationToolStripMenuItem.Image = global::DVLD.Properties.Resources.Delete_32_2;
            this.DeleteApplicationToolStripMenuItem.Name = "DeleteApplicationToolStripMenuItem";
            this.DeleteApplicationToolStripMenuItem.Size = new System.Drawing.Size(341, 38);
            this.DeleteApplicationToolStripMenuItem.Text = "Delete Application";
            this.DeleteApplicationToolStripMenuItem.Click += new System.EventHandler(this.DeleteApplicationToolStripMenuItem_Click);
            // 
            // CancelApplicationToolStripMenuItem
            // 
            this.CancelApplicationToolStripMenuItem.Image = global::DVLD.Properties.Resources.Delete_32;
            this.CancelApplicationToolStripMenuItem.Name = "CancelApplicationToolStripMenuItem";
            this.CancelApplicationToolStripMenuItem.Size = new System.Drawing.Size(341, 38);
            this.CancelApplicationToolStripMenuItem.Text = "Cancel Application";
            this.CancelApplicationToolStripMenuItem.Click += new System.EventHandler(this.CancelApplicationToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(338, 6);
            // 
            // SechduleTestsToolStripMenuItem
            // 
            this.SechduleTestsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scheduleViToolStripMenuItem,
            this.scheduleWrittenTestToolStripMenuItem,
            this.scheduleStreetTestToolStripMenuItem});
            this.SechduleTestsToolStripMenuItem.Image = global::DVLD.Properties.Resources.Schedule_Test_32;
            this.SechduleTestsToolStripMenuItem.Name = "SechduleTestsToolStripMenuItem";
            this.SechduleTestsToolStripMenuItem.Size = new System.Drawing.Size(341, 38);
            this.SechduleTestsToolStripMenuItem.Text = "Sechdule Tests";
            // 
            // scheduleViToolStripMenuItem
            // 
            this.scheduleViToolStripMenuItem.Image = global::DVLD.Properties.Resources.Vision_Test_32;
            this.scheduleViToolStripMenuItem.Name = "scheduleViToolStripMenuItem";
            this.scheduleViToolStripMenuItem.Size = new System.Drawing.Size(271, 38);
            this.scheduleViToolStripMenuItem.Text = "Schedule Vision Test";
            this.scheduleViToolStripMenuItem.Click += new System.EventHandler(this.scheduleViToolStripMenuItem_Click);
            // 
            // scheduleWrittenTestToolStripMenuItem
            // 
            this.scheduleWrittenTestToolStripMenuItem.Image = global::DVLD.Properties.Resources.Written_Test_32;
            this.scheduleWrittenTestToolStripMenuItem.Name = "scheduleWrittenTestToolStripMenuItem";
            this.scheduleWrittenTestToolStripMenuItem.Size = new System.Drawing.Size(271, 38);
            this.scheduleWrittenTestToolStripMenuItem.Text = "Schedule Written Test";
            this.scheduleWrittenTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleWrittenTestToolStripMenuItem_Click);
            // 
            // scheduleStreetTestToolStripMenuItem
            // 
            this.scheduleStreetTestToolStripMenuItem.Image = global::DVLD.Properties.Resources.Street_Test_32;
            this.scheduleStreetTestToolStripMenuItem.Name = "scheduleStreetTestToolStripMenuItem";
            this.scheduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(271, 38);
            this.scheduleStreetTestToolStripMenuItem.Text = "Schedule Street Test";
            this.scheduleStreetTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleStreetTestToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(338, 6);
            // 
            // IssueDrivingLicenseToolStripMenuItem
            // 
            this.IssueDrivingLicenseToolStripMenuItem.Image = global::DVLD.Properties.Resources.IssueDrivingLicense_32;
            this.IssueDrivingLicenseToolStripMenuItem.Name = "IssueDrivingLicenseToolStripMenuItem";
            this.IssueDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(341, 38);
            this.IssueDrivingLicenseToolStripMenuItem.Text = "Issue Driving License (First Time)";
            this.IssueDrivingLicenseToolStripMenuItem.Click += new System.EventHandler(this.IssueDrivingLicenseToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(338, 6);
            // 
            // ShowLicensetoolStripMenuItem1
            // 
            this.ShowLicensetoolStripMenuItem1.Image = global::DVLD.Properties.Resources.License_View_32;
            this.ShowLicensetoolStripMenuItem1.Name = "ShowLicensetoolStripMenuItem1";
            this.ShowLicensetoolStripMenuItem1.Size = new System.Drawing.Size(341, 38);
            this.ShowLicensetoolStripMenuItem1.Text = "Show License";
            this.ShowLicensetoolStripMenuItem1.Click += new System.EventHandler(this.ShowLicensetoolStripMenuItem1_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(338, 6);
            // 
            // ShowPersonLicenseHistorytoolStripMenuItem2
            // 
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Image = global::DVLD.Properties.Resources.PersonLicenseHistory_32;
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Name = "ShowPersonLicenseHistorytoolStripMenuItem2";
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Size = new System.Drawing.Size(341, 38);
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Text = "Show Person License History";
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Click += new System.EventHandler(this.ShowPersonLicenseHistorytoolStripMenuItem2_Click);
            // 
            // lblNumberOfRecord
            // 
            this.lblNumberOfRecord.AutoSize = true;
            this.lblNumberOfRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfRecord.Location = new System.Drawing.Point(125, 745);
            this.lblNumberOfRecord.Name = "lblNumberOfRecord";
            this.lblNumberOfRecord.Size = new System.Drawing.Size(43, 24);
            this.lblNumberOfRecord.TabIndex = 38;
            this.lblNumberOfRecord.Text = "???";
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.Location = new System.Drawing.Point(8, 745);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(111, 24);
            this.lblRecord.TabIndex = 37;
            this.lblRecord.Text = "# Record:";
            // 
            // cbFilter
            // 
            this.cbFilter.BackColor = System.Drawing.SystemColors.Window;
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Items.AddRange(new object[] {
            "None",
            "L.D.LAppID",
            "National No.",
            "FullName",
            "Status"});
            this.cbFilter.Location = new System.Drawing.Point(114, 343);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(209, 29);
            this.cbFilter.TabIndex = 33;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterBy.Location = new System.Drawing.Point(15, 343);
            this.lblFilterBy.Name = "lblFilterBy";
            this.lblFilterBy.Size = new System.Drawing.Size(102, 24);
            this.lblFilterBy.TabIndex = 32;
            this.lblFilterBy.Text = "Filter By:";
            // 
            // txtSearchLDLApplication
            // 
            this.txtSearchLDLApplication.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchLDLApplication.Location = new System.Drawing.Point(329, 343);
            this.txtSearchLDLApplication.Multiline = true;
            this.txtSearchLDLApplication.Name = "txtSearchLDLApplication";
            this.txtSearchLDLApplication.Size = new System.Drawing.Size(243, 29);
            this.txtSearchLDLApplication.TabIndex = 34;
            this.txtSearchLDLApplication.TextChanged += new System.EventHandler(this.txtSearchLDLApplication_TextChanged);
            this.txtSearchLDLApplication.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearchLDLApplication_KeyPress);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(1152, 739);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 36;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddNewLDLApplication
            // 
            this.btnAddNewLDLApplication.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewLDLApplication.FlatAppearance.BorderSize = 2;
            this.btnAddNewLDLApplication.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAddNewLDLApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewLDLApplication.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewLDLApplication.Image = global::DVLD.Properties.Resources.New_Application_64;
            this.btnAddNewLDLApplication.Location = new System.Drawing.Point(1193, 311);
            this.btnAddNewLDLApplication.Name = "btnAddNewLDLApplication";
            this.btnAddNewLDLApplication.Size = new System.Drawing.Size(89, 71);
            this.btnAddNewLDLApplication.TabIndex = 35;
            this.btnAddNewLDLApplication.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddNewLDLApplication.UseVisualStyleBackColor = true;
            this.btnAddNewLDLApplication.Click += new System.EventHandler(this.btnAddNewLDLApplication_Click);
            // 
            // pbLocalDLApplication
            // 
            this.pbLocalDLApplication.Image = global::DVLD.Properties.Resources.Local_32;
            this.pbLocalDLApplication.Location = new System.Drawing.Point(704, 117);
            this.pbLocalDLApplication.Name = "pbLocalDLApplication";
            this.pbLocalDLApplication.Size = new System.Drawing.Size(53, 46);
            this.pbLocalDLApplication.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLocalDLApplication.TabIndex = 31;
            this.pbLocalDLApplication.TabStop = false;
            // 
            // pbManageLDLApplication
            // 
            this.pbManageLDLApplication.Image = global::DVLD.Properties.Resources.Applications;
            this.pbManageLDLApplication.Location = new System.Drawing.Point(542, 51);
            this.pbManageLDLApplication.Name = "pbManageLDLApplication";
            this.pbManageLDLApplication.Size = new System.Drawing.Size(179, 175);
            this.pbManageLDLApplication.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManageLDLApplication.TabIndex = 29;
            this.pbManageLDLApplication.TabStop = false;
            // 
            // btnClose1
            // 
            this.btnClose1.FlatAppearance.BorderSize = 0;
            this.btnClose1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.btnClose1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose1.Image = global::DVLD.Properties.Resources.closeBlack32;
            this.btnClose1.Location = new System.Drawing.Point(1252, 2);
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.Size = new System.Drawing.Size(44, 40);
            this.btnClose1.TabIndex = 28;
            this.btnClose1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose1.UseVisualStyleBackColor = true;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // frmListLocalDrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1298, 806);
            this.Controls.Add(this.dgvListLDLApplications);
            this.Controls.Add(this.lblNumberOfRecord);
            this.Controls.Add(this.lblRecord);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddNewLDLApplication);
            this.Controls.Add(this.txtSearchLDLApplication);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lblFilterBy);
            this.Controls.Add(this.pbLocalDLApplication);
            this.Controls.Add(this.lblLocalDrivingLicenseApplications);
            this.Controls.Add(this.pbManageLDLApplication);
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.LableLocalDrivingLicenseApplications);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmListLocalDrivingLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmListLocalDrivingLicenseApplications";
            this.Load += new System.EventHandler(this.frmListLocalDrivingLicenseApplication_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListLDLApplications)).EndInit();
            this.cmsEditOnApplication.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLocalDLApplication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageLDLApplication)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LableLocalDrivingLicenseApplications;
        private System.Windows.Forms.Button btnClose1;
        private System.Windows.Forms.Label lblLocalDrivingLicenseApplications;
        private System.Windows.Forms.PictureBox pbManageLDLApplication;
        private System.Windows.Forms.PictureBox pbLocalDLApplication;
        private System.Windows.Forms.DataGridView dgvListLDLApplications;
        private System.Windows.Forms.Label lblNumberOfRecord;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAddNewLDLApplication;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label lblFilterBy;
        private System.Windows.Forms.TextBox txtSearchLDLApplication;
        private System.Windows.Forms.ContextMenuStrip cmsEditOnApplication;
        private System.Windows.Forms.ToolStripMenuItem showApplicationDetialsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem EditApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DeleteApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CancelApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem SechduleTestsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem IssueDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem ShowLicensetoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem ShowPersonLicenseHistorytoolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem scheduleViToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleWrittenTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleStreetTestToolStripMenuItem;
    }
}