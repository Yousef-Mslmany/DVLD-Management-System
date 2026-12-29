namespace DVLD.Applications.Application_Test_Types
{
    partial class frmListTestTypes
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
            this.lblListTestTypes = new System.Windows.Forms.Label();
            this.lblManageTestTypes = new System.Windows.Forms.Label();
            this.dgvListTestTypes = new System.Windows.Forms.DataGridView();
            this.lblNumberOfRecord = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.cmsEditOnApplicationTestTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnClose1 = new System.Windows.Forms.Button();
            this.pbManageTestTypes = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListTestTypes)).BeginInit();
            this.cmsEditOnApplicationTestTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageTestTypes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblListTestTypes
            // 
            this.lblListTestTypes.AutoSize = true;
            this.lblListTestTypes.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListTestTypes.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblListTestTypes.Location = new System.Drawing.Point(1, 3);
            this.lblListTestTypes.Name = "lblListTestTypes";
            this.lblListTestTypes.Size = new System.Drawing.Size(99, 17);
            this.lblListTestTypes.TabIndex = 28;
            this.lblListTestTypes.Text = "List Test Types";
            // 
            // lblManageTestTypes
            // 
            this.lblManageTestTypes.AutoSize = true;
            this.lblManageTestTypes.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageTestTypes.ForeColor = System.Drawing.Color.Firebrick;
            this.lblManageTestTypes.Location = new System.Drawing.Point(243, 254);
            this.lblManageTestTypes.Name = "lblManageTestTypes";
            this.lblManageTestTypes.Size = new System.Drawing.Size(275, 33);
            this.lblManageTestTypes.TabIndex = 31;
            this.lblManageTestTypes.Text = "Manage Test Types";
            // 
            // dgvListTestTypes
            // 
            this.dgvListTestTypes.AllowUserToAddRows = false;
            this.dgvListTestTypes.AllowUserToDeleteRows = false;
            this.dgvListTestTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvListTestTypes.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvListTestTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListTestTypes.ContextMenuStrip = this.cmsEditOnApplicationTestTypes;
            this.dgvListTestTypes.Location = new System.Drawing.Point(18, 304);
            this.dgvListTestTypes.Name = "dgvListTestTypes";
            this.dgvListTestTypes.ReadOnly = true;
            this.dgvListTestTypes.RowHeadersWidth = 51;
            this.dgvListTestTypes.RowTemplate.Height = 26;
            this.dgvListTestTypes.Size = new System.Drawing.Size(731, 321);
            this.dgvListTestTypes.TabIndex = 32;
            // 
            // lblNumberOfRecord
            // 
            this.lblNumberOfRecord.AutoSize = true;
            this.lblNumberOfRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfRecord.Location = new System.Drawing.Point(131, 637);
            this.lblNumberOfRecord.Name = "lblNumberOfRecord";
            this.lblNumberOfRecord.Size = new System.Drawing.Size(43, 24);
            this.lblNumberOfRecord.TabIndex = 36;
            this.lblNumberOfRecord.Text = "???";
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.Location = new System.Drawing.Point(14, 637);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(111, 24);
            this.lblRecord.TabIndex = 35;
            this.lblRecord.Text = "# Record:";
            // 
            // cmsEditOnApplicationTestTypes
            // 
            this.cmsEditOnApplicationTestTypes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsEditOnApplicationTestTypes.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.cmsEditOnApplicationTestTypes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem});
            this.cmsEditOnApplicationTestTypes.Name = "cmsEditOnPerson";
            this.cmsEditOnApplicationTestTypes.Size = new System.Drawing.Size(207, 42);
            // 
            // btnClose1
            // 
            this.btnClose1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose1.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose1.Location = new System.Drawing.Point(619, 631);
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.Size = new System.Drawing.Size(130, 38);
            this.btnClose1.TabIndex = 33;
            this.btnClose1.Text = "Close";
            this.btnClose1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose1.UseVisualStyleBackColor = true;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // pbManageTestTypes
            // 
            this.pbManageTestTypes.Image = global::DVLD.Properties.Resources.TestType_512;
            this.pbManageTestTypes.Location = new System.Drawing.Point(291, 57);
            this.pbManageTestTypes.Name = "pbManageTestTypes";
            this.pbManageTestTypes.Size = new System.Drawing.Size(179, 175);
            this.pbManageTestTypes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManageTestTypes.TabIndex = 30;
            this.pbManageTestTypes.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.closeBlack32;
            this.btnClose.Location = new System.Drawing.Point(714, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(44, 40);
            this.btnClose.TabIndex = 29;
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD.Properties.Resources.edit_32;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(226, 38);
            this.editToolStripMenuItem.Text = "Edit Test Types";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // frmListApplicationTestTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(761, 682);
            this.Controls.Add(this.lblNumberOfRecord);
            this.Controls.Add(this.lblRecord);
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.dgvListTestTypes);
            this.Controls.Add(this.lblManageTestTypes);
            this.Controls.Add(this.pbManageTestTypes);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblListTestTypes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmListApplicationTestTypes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmListApplicationTestTypes";
            this.Load += new System.EventHandler(this.frmListApplicationTestTypes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListTestTypes)).EndInit();
            this.cmsEditOnApplicationTestTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbManageTestTypes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblListTestTypes;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pbManageTestTypes;
        private System.Windows.Forms.Label lblManageTestTypes;
        private System.Windows.Forms.DataGridView dgvListTestTypes;
        private System.Windows.Forms.Button btnClose1;
        private System.Windows.Forms.Label lblNumberOfRecord;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.ContextMenuStrip cmsEditOnApplicationTestTypes;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
    }
}