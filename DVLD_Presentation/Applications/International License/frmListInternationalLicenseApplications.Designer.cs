namespace DVLD.Applications.International_License
{
    partial class frmListInternationallicenseApplications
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
            this.lblLocalDrivingLicenseApplications = new System.Windows.Forms.Label();
            this.dgvListILApplications = new System.Windows.Forms.DataGridView();
            this.cmsEditOnApplication = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showPersonDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowLicenseDetailstoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowPersonLicenseHistorytoolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNumberOfRecord = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.txtSearchILApplication = new System.Windows.Forms.TextBox();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddNewILApplication = new System.Windows.Forms.Button();
            this.pbLocalDLApplication = new System.Windows.Forms.PictureBox();
            this.pbManageLDLApplication = new System.Windows.Forms.PictureBox();
            this.cbIsReleased = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListILApplications)).BeginInit();
            this.cmsEditOnApplication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLocalDLApplication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageLDLApplication)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLocalDrivingLicenseApplications
            // 
            this.lblLocalDrivingLicenseApplications.AutoSize = true;
            this.lblLocalDrivingLicenseApplications.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalDrivingLicenseApplications.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLocalDrivingLicenseApplications.Location = new System.Drawing.Point(251, 250);
            this.lblLocalDrivingLicenseApplications.Name = "lblLocalDrivingLicenseApplications";
            this.lblLocalDrivingLicenseApplications.Size = new System.Drawing.Size(475, 33);
            this.lblLocalDrivingLicenseApplications.TabIndex = 33;
            this.lblLocalDrivingLicenseApplications.Text = "International License Applications";
            // 
            // dgvListILApplications
            // 
            this.dgvListILApplications.AllowUserToAddRows = false;
            this.dgvListILApplications.AllowUserToDeleteRows = false;
            this.dgvListILApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListILApplications.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvListILApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListILApplications.ContextMenuStrip = this.cmsEditOnApplication;
            this.dgvListILApplications.Location = new System.Drawing.Point(12, 359);
            this.dgvListILApplications.Name = "dgvListILApplications";
            this.dgvListILApplications.ReadOnly = true;
            this.dgvListILApplications.RowHeadersWidth = 51;
            this.dgvListILApplications.RowTemplate.Height = 26;
            this.dgvListILApplications.Size = new System.Drawing.Size(952, 325);
            this.dgvListILApplications.TabIndex = 47;
            // 
            // cmsEditOnApplication
            // 
            this.cmsEditOnApplication.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsEditOnApplication.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.cmsEditOnApplication.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPersonDetailsToolStripMenuItem,
            this.ShowLicenseDetailstoolStripMenuItem1,
            this.ShowPersonLicenseHistorytoolStripMenuItem2});
            this.cmsEditOnApplication.Name = "cmsEditOnPerson";
            this.cmsEditOnApplication.Size = new System.Drawing.Size(312, 118);
            // 
            // showPersonDetailsToolStripMenuItem
            // 
            this.showPersonDetailsToolStripMenuItem.Image = global::DVLD.Properties.Resources.PersonDetails_32;
            this.showPersonDetailsToolStripMenuItem.Name = "showPersonDetailsToolStripMenuItem";
            this.showPersonDetailsToolStripMenuItem.Size = new System.Drawing.Size(311, 38);
            this.showPersonDetailsToolStripMenuItem.Text = "Show Person Detials";
            this.showPersonDetailsToolStripMenuItem.Click += new System.EventHandler(this.showPersonDetailsToolStripMenuItem_Click);
            // 
            // ShowLicenseDetailstoolStripMenuItem1
            // 
            this.ShowLicenseDetailstoolStripMenuItem1.Image = global::DVLD.Properties.Resources.License_View_32;
            this.ShowLicenseDetailstoolStripMenuItem1.Name = "ShowLicenseDetailstoolStripMenuItem1";
            this.ShowLicenseDetailstoolStripMenuItem1.Size = new System.Drawing.Size(311, 38);
            this.ShowLicenseDetailstoolStripMenuItem1.Text = "Show License Detials";
            this.ShowLicenseDetailstoolStripMenuItem1.Click += new System.EventHandler(this.ShowLicenseDetailstoolStripMenuItem1_Click);
            // 
            // ShowPersonLicenseHistorytoolStripMenuItem2
            // 
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Image = global::DVLD.Properties.Resources.PersonLicenseHistory_32;
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Name = "ShowPersonLicenseHistorytoolStripMenuItem2";
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Size = new System.Drawing.Size(311, 38);
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Text = "Show Person License History";
            this.ShowPersonLicenseHistorytoolStripMenuItem2.Click += new System.EventHandler(this.ShowPersonLicenseHistorytoolStripMenuItem2_Click);
            // 
            // lblNumberOfRecord
            // 
            this.lblNumberOfRecord.AutoSize = true;
            this.lblNumberOfRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfRecord.Location = new System.Drawing.Point(127, 705);
            this.lblNumberOfRecord.Name = "lblNumberOfRecord";
            this.lblNumberOfRecord.Size = new System.Drawing.Size(43, 24);
            this.lblNumberOfRecord.TabIndex = 46;
            this.lblNumberOfRecord.Text = "???";
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.Location = new System.Drawing.Point(10, 705);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(111, 24);
            this.lblRecord.TabIndex = 45;
            this.lblRecord.Text = "# Record:";
            // 
            // txtSearchILApplication
            // 
            this.txtSearchILApplication.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchILApplication.Location = new System.Drawing.Point(329, 314);
            this.txtSearchILApplication.Multiline = true;
            this.txtSearchILApplication.Name = "txtSearchILApplication";
            this.txtSearchILApplication.Size = new System.Drawing.Size(243, 29);
            this.txtSearchILApplication.TabIndex = 42;
            this.txtSearchILApplication.TextChanged += new System.EventHandler(this.txtSearchILApplication_TextChanged);
            this.txtSearchILApplication.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearchILApplication_KeyPress);
            // 
            // cbFilter
            // 
            this.cbFilter.BackColor = System.Drawing.SystemColors.Window;
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Items.AddRange(new object[] {
            "None",
            "International License ID",
            "Application ID",
            "Driver ID",
            "Local License ID",
            "Is Active"});
            this.cbFilter.Location = new System.Drawing.Point(114, 314);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(209, 29);
            this.cbFilter.TabIndex = 41;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged_1);
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterBy.Location = new System.Drawing.Point(15, 314);
            this.lblFilterBy.Name = "lblFilterBy";
            this.lblFilterBy.Size = new System.Drawing.Size(102, 24);
            this.lblFilterBy.TabIndex = 40;
            this.lblFilterBy.Text = "Filter By:";
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(834, 699);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 38);
            this.btnClose.TabIndex = 44;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddNewILApplication
            // 
            this.btnAddNewILApplication.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewILApplication.FlatAppearance.BorderSize = 2;
            this.btnAddNewILApplication.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAddNewILApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewILApplication.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewILApplication.Image = global::DVLD.Properties.Resources.New_Application_64;
            this.btnAddNewILApplication.Location = new System.Drawing.Point(875, 282);
            this.btnAddNewILApplication.Name = "btnAddNewILApplication";
            this.btnAddNewILApplication.Size = new System.Drawing.Size(89, 71);
            this.btnAddNewILApplication.TabIndex = 43;
            this.btnAddNewILApplication.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddNewILApplication.UseVisualStyleBackColor = true;
            this.btnAddNewILApplication.Click += new System.EventHandler(this.btnAddNewILApplication_Click);
            // 
            // pbLocalDLApplication
            // 
            this.pbLocalDLApplication.Image = global::DVLD.Properties.Resources.International_32;
            this.pbLocalDLApplication.Location = new System.Drawing.Point(552, 96);
            this.pbLocalDLApplication.Name = "pbLocalDLApplication";
            this.pbLocalDLApplication.Size = new System.Drawing.Size(53, 46);
            this.pbLocalDLApplication.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLocalDLApplication.TabIndex = 34;
            this.pbLocalDLApplication.TabStop = false;
            // 
            // pbManageLDLApplication
            // 
            this.pbManageLDLApplication.Image = global::DVLD.Properties.Resources.Applications;
            this.pbManageLDLApplication.Location = new System.Drawing.Point(399, 56);
            this.pbManageLDLApplication.Name = "pbManageLDLApplication";
            this.pbManageLDLApplication.Size = new System.Drawing.Size(179, 175);
            this.pbManageLDLApplication.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManageLDLApplication.TabIndex = 32;
            this.pbManageLDLApplication.TabStop = false;
            // 
            // cbIsReleased
            // 
            this.cbIsReleased.BackColor = System.Drawing.SystemColors.Window;
            this.cbIsReleased.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbIsReleased.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsReleased.FormattingEnabled = true;
            this.cbIsReleased.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.cbIsReleased.Location = new System.Drawing.Point(329, 314);
            this.cbIsReleased.Name = "cbIsReleased";
            this.cbIsReleased.Size = new System.Drawing.Size(98, 29);
            this.cbIsReleased.TabIndex = 48;
            this.cbIsReleased.SelectedIndexChanged += new System.EventHandler(this.cbIsReleased_SelectedIndexChanged);
            // 
            // frmListInternationallicenseApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(977, 759);
            this.Controls.Add(this.cbIsReleased);
            this.Controls.Add(this.dgvListILApplications);
            this.Controls.Add(this.lblNumberOfRecord);
            this.Controls.Add(this.lblRecord);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddNewILApplication);
            this.Controls.Add(this.txtSearchILApplication);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lblFilterBy);
            this.Controls.Add(this.pbLocalDLApplication);
            this.Controls.Add(this.lblLocalDrivingLicenseApplications);
            this.Controls.Add(this.pbManageLDLApplication);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmListInternationallicenseApplications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "List International license Applications";
            this.Load += new System.EventHandler(this.frmListInternationallicenseApplications_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListILApplications)).EndInit();
            this.cmsEditOnApplication.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLocalDLApplication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageLDLApplication)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbLocalDLApplication;
        private System.Windows.Forms.Label lblLocalDrivingLicenseApplications;
        private System.Windows.Forms.PictureBox pbManageLDLApplication;
        private System.Windows.Forms.DataGridView dgvListILApplications;
        private System.Windows.Forms.Label lblNumberOfRecord;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAddNewILApplication;
        private System.Windows.Forms.TextBox txtSearchILApplication;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label lblFilterBy;
        private System.Windows.Forms.ContextMenuStrip cmsEditOnApplication;
        private System.Windows.Forms.ToolStripMenuItem showPersonDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ShowLicenseDetailstoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ShowPersonLicenseHistorytoolStripMenuItem2;
        private System.Windows.Forms.ComboBox cbIsReleased;
    }
}