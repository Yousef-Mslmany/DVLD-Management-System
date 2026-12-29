namespace DVLD.Applications
{
    partial class frmListApplicationTypes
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
            this.lblManageApplicationTypes = new System.Windows.Forms.Label();
            this.lblManageApplication = new System.Windows.Forms.Label();
            this.dgvListApplicationTypes = new System.Windows.Forms.DataGridView();
            this.cmsEditOnApplicationTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNumberOfRecord = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.btnClose1 = new System.Windows.Forms.Button();
            this.pbManageApplications = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListApplicationTypes)).BeginInit();
            this.cmsEditOnApplicationTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // lblManageApplicationTypes
            // 
            this.lblManageApplicationTypes.AutoSize = true;
            this.lblManageApplicationTypes.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageApplicationTypes.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblManageApplicationTypes.Location = new System.Drawing.Point(3, 3);
            this.lblManageApplicationTypes.Name = "lblManageApplicationTypes";
            this.lblManageApplicationTypes.Size = new System.Drawing.Size(165, 17);
            this.lblManageApplicationTypes.TabIndex = 27;
            this.lblManageApplicationTypes.Text = "Manage Application Types";
            // 
            // lblManageApplication
            // 
            this.lblManageApplication.AutoSize = true;
            this.lblManageApplication.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageApplication.ForeColor = System.Drawing.Color.Firebrick;
            this.lblManageApplication.Location = new System.Drawing.Point(196, 233);
            this.lblManageApplication.Name = "lblManageApplication";
            this.lblManageApplication.Size = new System.Drawing.Size(368, 33);
            this.lblManageApplication.TabIndex = 30;
            this.lblManageApplication.Text = "Manage Application Types";
            // 
            // dgvListApplicationTypes
            // 
            this.dgvListApplicationTypes.AllowUserToAddRows = false;
            this.dgvListApplicationTypes.AllowUserToDeleteRows = false;
            this.dgvListApplicationTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvListApplicationTypes.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvListApplicationTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListApplicationTypes.ContextMenuStrip = this.cmsEditOnApplicationTypes;
            this.dgvListApplicationTypes.Location = new System.Drawing.Point(12, 291);
            this.dgvListApplicationTypes.Name = "dgvListApplicationTypes";
            this.dgvListApplicationTypes.ReadOnly = true;
            this.dgvListApplicationTypes.RowHeadersWidth = 51;
            this.dgvListApplicationTypes.RowTemplate.Height = 26;
            this.dgvListApplicationTypes.Size = new System.Drawing.Size(731, 321);
            this.dgvListApplicationTypes.TabIndex = 31;
            // 
            // cmsEditOnApplicationTypes
            // 
            this.cmsEditOnApplicationTypes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsEditOnApplicationTypes.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.cmsEditOnApplicationTypes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem});
            this.cmsEditOnApplicationTypes.Name = "cmsEditOnPerson";
            this.cmsEditOnApplicationTypes.Size = new System.Drawing.Size(264, 42);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD.Properties.Resources.edit_32;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.editToolStripMenuItem.Text = "Edit Application Types";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // lblNumberOfRecord
            // 
            this.lblNumberOfRecord.AutoSize = true;
            this.lblNumberOfRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfRecord.Location = new System.Drawing.Point(129, 624);
            this.lblNumberOfRecord.Name = "lblNumberOfRecord";
            this.lblNumberOfRecord.Size = new System.Drawing.Size(43, 24);
            this.lblNumberOfRecord.TabIndex = 34;
            this.lblNumberOfRecord.Text = "???";
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.Location = new System.Drawing.Point(12, 624);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(111, 24);
            this.lblRecord.TabIndex = 33;
            this.lblRecord.Text = "# Record:";
            // 
            // btnClose1
            // 
            this.btnClose1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose1.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose1.Location = new System.Drawing.Point(613, 618);
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.Size = new System.Drawing.Size(130, 38);
            this.btnClose1.TabIndex = 32;
            this.btnClose1.Text = "Close";
            this.btnClose1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose1.UseVisualStyleBackColor = true;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // pbManageApplications
            // 
            this.pbManageApplications.Image = global::DVLD.Properties.Resources.Application_Types_512;
            this.pbManageApplications.Location = new System.Drawing.Point(291, 40);
            this.pbManageApplications.Name = "pbManageApplications";
            this.pbManageApplications.Size = new System.Drawing.Size(179, 175);
            this.pbManageApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManageApplications.TabIndex = 29;
            this.pbManageApplications.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.closeBlack32;
            this.btnClose.Location = new System.Drawing.Point(714, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(44, 40);
            this.btnClose.TabIndex = 28;
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmListApplicationTypes
            // 
            this.AcceptButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CancelButton = this.btnClose1;
            this.ClientSize = new System.Drawing.Size(761, 673);
            this.ContextMenuStrip = this.cmsEditOnApplicationTypes;
            this.Controls.Add(this.lblNumberOfRecord);
            this.Controls.Add(this.lblRecord);
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.dgvListApplicationTypes);
            this.Controls.Add(this.lblManageApplication);
            this.Controls.Add(this.pbManageApplications);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblManageApplicationTypes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmListApplicationTypes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmApplicationType";
            this.Load += new System.EventHandler(this.frmListApplicationType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListApplicationTypes)).EndInit();
            this.cmsEditOnApplicationTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbManageApplications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblManageApplicationTypes;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pbManageApplications;
        private System.Windows.Forms.Label lblManageApplication;
        private System.Windows.Forms.DataGridView dgvListApplicationTypes;
        private System.Windows.Forms.Button btnClose1;
        private System.Windows.Forms.Label lblNumberOfRecord;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.ContextMenuStrip cmsEditOnApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
    }
}