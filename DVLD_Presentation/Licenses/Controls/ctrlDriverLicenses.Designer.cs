namespace DVLD.Licenses.Controls
{
    partial class ctrlDriverLicenses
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tcLicenseHistory = new System.Windows.Forms.TabControl();
            this.tpLocalLicenseHistory = new System.Windows.Forms.TabPage();
            this.dgvLocalLicenseHistory = new System.Windows.Forms.DataGridView();
            this.cmsLocalLicenseHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showLocalLicenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNumberLocalLicenses = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tpInternationalLicenseHistory = new System.Windows.Forms.TabPage();
            this.dgvInternationalLicenseHistory = new System.Windows.Forms.DataGridView();
            this.cmsInternationalLicenseHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.InternationalLicenseHistoryToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNumberInternationalLicenses = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.lblLocalLicenseHistory = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.tcLicenseHistory.SuspendLayout();
            this.tpLocalLicenseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenseHistory)).BeginInit();
            this.cmsLocalLicenseHistory.SuspendLayout();
            this.tpInternationalLicenseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenseHistory)).BeginInit();
            this.cmsInternationalLicenseHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tcLicenseHistory);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1143, 371);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driver License";
            // 
            // tcLicenseHistory
            // 
            this.tcLicenseHistory.Controls.Add(this.tpLocalLicenseHistory);
            this.tcLicenseHistory.Controls.Add(this.tpInternationalLicenseHistory);
            this.tcLicenseHistory.Location = new System.Drawing.Point(6, 42);
            this.tcLicenseHistory.Name = "tcLicenseHistory";
            this.tcLicenseHistory.SelectedIndex = 0;
            this.tcLicenseHistory.Size = new System.Drawing.Size(1131, 323);
            this.tcLicenseHistory.TabIndex = 0;
            // 
            // tpLocalLicenseHistory
            // 
            this.tpLocalLicenseHistory.Controls.Add(this.dgvLocalLicenseHistory);
            this.tpLocalLicenseHistory.Controls.Add(this.lblNumberLocalLicenses);
            this.tpLocalLicenseHistory.Controls.Add(this.label2);
            this.tpLocalLicenseHistory.Controls.Add(this.label3);
            this.tpLocalLicenseHistory.Location = new System.Drawing.Point(4, 33);
            this.tpLocalLicenseHistory.Name = "tpLocalLicenseHistory";
            this.tpLocalLicenseHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tpLocalLicenseHistory.Size = new System.Drawing.Size(1123, 286);
            this.tpLocalLicenseHistory.TabIndex = 0;
            this.tpLocalLicenseHistory.Text = "Local";
            this.tpLocalLicenseHistory.UseVisualStyleBackColor = true;
            // 
            // dgvLocalLicenseHistory
            // 
            this.dgvLocalLicenseHistory.AllowUserToAddRows = false;
            this.dgvLocalLicenseHistory.AllowUserToDeleteRows = false;
            this.dgvLocalLicenseHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvLocalLicenseHistory.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvLocalLicenseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalLicenseHistory.ContextMenuStrip = this.cmsLocalLicenseHistory;
            this.dgvLocalLicenseHistory.Location = new System.Drawing.Point(6, 42);
            this.dgvLocalLicenseHistory.Name = "dgvLocalLicenseHistory";
            this.dgvLocalLicenseHistory.ReadOnly = true;
            this.dgvLocalLicenseHistory.RowHeadersWidth = 51;
            this.dgvLocalLicenseHistory.RowTemplate.Height = 26;
            this.dgvLocalLicenseHistory.Size = new System.Drawing.Size(1111, 195);
            this.dgvLocalLicenseHistory.TabIndex = 40;
            // 
            // cmsLocalLicenseHistory
            // 
            this.cmsLocalLicenseHistory.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.cmsLocalLicenseHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLocalLicenseInfoToolStripMenuItem});
            this.cmsLocalLicenseHistory.Name = "cmsLocalLicenseHistory";
            this.cmsLocalLicenseHistory.Size = new System.Drawing.Size(213, 42);
            // 
            // showLocalLicenseInfoToolStripMenuItem
            // 
            this.showLocalLicenseInfoToolStripMenuItem.Image = global::DVLD.Properties.Resources.License_View_322;
            this.showLocalLicenseInfoToolStripMenuItem.Name = "showLocalLicenseInfoToolStripMenuItem";
            this.showLocalLicenseInfoToolStripMenuItem.Size = new System.Drawing.Size(212, 38);
            this.showLocalLicenseInfoToolStripMenuItem.Text = "Show License Info";
            this.showLocalLicenseInfoToolStripMenuItem.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem_Click);
            // 
            // lblNumberLocalLicenses
            // 
            this.lblNumberLocalLicenses.AutoSize = true;
            this.lblNumberLocalLicenses.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberLocalLicenses.Location = new System.Drawing.Point(123, 249);
            this.lblNumberLocalLicenses.Name = "lblNumberLocalLicenses";
            this.lblNumberLocalLicenses.Size = new System.Drawing.Size(43, 24);
            this.lblNumberLocalLicenses.TabIndex = 30;
            this.lblNumberLocalLicenses.Text = "???";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 249);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 24);
            this.label2.TabIndex = 29;
            this.label2.Text = "# Record:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(6, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(228, 24);
            this.label3.TabIndex = 27;
            this.label3.Text = "Local License History:";
            // 
            // tpInternationalLicenseHistory
            // 
            this.tpInternationalLicenseHistory.Controls.Add(this.dgvInternationalLicenseHistory);
            this.tpInternationalLicenseHistory.Controls.Add(this.lblNumberInternationalLicenses);
            this.tpInternationalLicenseHistory.Controls.Add(this.lblRecord);
            this.tpInternationalLicenseHistory.Controls.Add(this.lblLocalLicenseHistory);
            this.tpInternationalLicenseHistory.Location = new System.Drawing.Point(4, 33);
            this.tpInternationalLicenseHistory.Name = "tpInternationalLicenseHistory";
            this.tpInternationalLicenseHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tpInternationalLicenseHistory.Size = new System.Drawing.Size(1123, 286);
            this.tpInternationalLicenseHistory.TabIndex = 1;
            this.tpInternationalLicenseHistory.Text = "International";
            this.tpInternationalLicenseHistory.UseVisualStyleBackColor = true;
            // 
            // dgvInternationalLicenseHistory
            // 
            this.dgvInternationalLicenseHistory.AllowUserToAddRows = false;
            this.dgvInternationalLicenseHistory.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenseHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvInternationalLicenseHistory.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvInternationalLicenseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalLicenseHistory.ContextMenuStrip = this.cmsInternationalLicenseHistory;
            this.dgvInternationalLicenseHistory.Location = new System.Drawing.Point(6, 42);
            this.dgvInternationalLicenseHistory.Name = "dgvInternationalLicenseHistory";
            this.dgvInternationalLicenseHistory.ReadOnly = true;
            this.dgvInternationalLicenseHistory.RowHeadersWidth = 51;
            this.dgvInternationalLicenseHistory.RowTemplate.Height = 26;
            this.dgvInternationalLicenseHistory.Size = new System.Drawing.Size(1111, 190);
            this.dgvInternationalLicenseHistory.TabIndex = 41;
            // 
            // cmsInternationalLicenseHistory
            // 
            this.cmsInternationalLicenseHistory.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.cmsInternationalLicenseHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.InternationalLicenseHistoryToolStripMenuItem1});
            this.cmsInternationalLicenseHistory.Name = "cmsLocalLicenseHistory";
            this.cmsInternationalLicenseHistory.Size = new System.Drawing.Size(227, 70);
            // 
            // InternationalLicenseHistoryToolStripMenuItem1
            // 
            this.InternationalLicenseHistoryToolStripMenuItem1.Image = global::DVLD.Properties.Resources.License_View_322;
            this.InternationalLicenseHistoryToolStripMenuItem1.Name = "InternationalLicenseHistoryToolStripMenuItem1";
            this.InternationalLicenseHistoryToolStripMenuItem1.Size = new System.Drawing.Size(226, 38);
            this.InternationalLicenseHistoryToolStripMenuItem1.Text = "Show License Info";
            this.InternationalLicenseHistoryToolStripMenuItem1.Click += new System.EventHandler(this.InternationalLicenseHistoryToolStripMenuItem1_Click);
            // 
            // lblNumberInternationalLicenses
            // 
            this.lblNumberInternationalLicenses.AutoSize = true;
            this.lblNumberInternationalLicenses.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberInternationalLicenses.Location = new System.Drawing.Point(123, 246);
            this.lblNumberInternationalLicenses.Name = "lblNumberInternationalLicenses";
            this.lblNumberInternationalLicenses.Size = new System.Drawing.Size(43, 24);
            this.lblNumberInternationalLicenses.TabIndex = 30;
            this.lblNumberInternationalLicenses.Text = "???";
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.Location = new System.Drawing.Point(6, 246);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(111, 24);
            this.lblRecord.TabIndex = 29;
            this.lblRecord.Text = "# Record:";
            // 
            // lblLocalLicenseHistory
            // 
            this.lblLocalLicenseHistory.AutoSize = true;
            this.lblLocalLicenseHistory.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblLocalLicenseHistory.Location = new System.Drawing.Point(6, 15);
            this.lblLocalLicenseHistory.Name = "lblLocalLicenseHistory";
            this.lblLocalLicenseHistory.Size = new System.Drawing.Size(310, 24);
            this.lblLocalLicenseHistory.TabIndex = 27;
            this.lblLocalLicenseHistory.Text = "International License History:";
            // 
            // ctrlDriverLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrlDriverLicenses";
            this.Size = new System.Drawing.Size(1149, 377);
            this.groupBox1.ResumeLayout(false);
            this.tcLicenseHistory.ResumeLayout(false);
            this.tpLocalLicenseHistory.ResumeLayout(false);
            this.tpLocalLicenseHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenseHistory)).EndInit();
            this.cmsLocalLicenseHistory.ResumeLayout(false);
            this.tpInternationalLicenseHistory.ResumeLayout(false);
            this.tpInternationalLicenseHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenseHistory)).EndInit();
            this.cmsInternationalLicenseHistory.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tcLicenseHistory;
        private System.Windows.Forms.TabPage tpLocalLicenseHistory;
        private System.Windows.Forms.TabPage tpInternationalLicenseHistory;
        private System.Windows.Forms.ContextMenuStrip cmsLocalLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem showLocalLicenseInfoToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsInternationalLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem InternationalLicenseHistoryToolStripMenuItem1;
        private System.Windows.Forms.Label lblNumberLocalLicenses;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNumberInternationalLicenses;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.Label lblLocalLicenseHistory;
        private System.Windows.Forms.DataGridView dgvLocalLicenseHistory;
        private System.Windows.Forms.DataGridView dgvInternationalLicenseHistory;
    }
}
