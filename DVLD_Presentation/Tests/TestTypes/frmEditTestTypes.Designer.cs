namespace DVLD.Applications.Application_Test_Types
{
    partial class frmEditTestTypes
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
            this.lblUpdateTestTypes = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblManageUpdateTestTypes = new System.Windows.Forms.Label();
            this.txtTestTypeFees = new System.Windows.Forms.TextBox();
            this.txtTestTypeTitle = new System.Windows.Forms.TextBox();
            this.pbTestTypeFees = new System.Windows.Forms.PictureBox();
            this.pbTestTypeTitle = new System.Windows.Forms.PictureBox();
            this.lblTestTypeID = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pbTestTypeDescription = new System.Windows.Forms.PictureBox();
            this.txtTestTypeDescription = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypeFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypeTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypeDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUpdateTestTypes
            // 
            this.lblUpdateTestTypes.AutoSize = true;
            this.lblUpdateTestTypes.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateTestTypes.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblUpdateTestTypes.Location = new System.Drawing.Point(2, 3);
            this.lblUpdateTestTypes.Name = "lblUpdateTestTypes";
            this.lblUpdateTestTypes.Size = new System.Drawing.Size(123, 17);
            this.lblUpdateTestTypes.TabIndex = 29;
            this.lblUpdateTestTypes.Text = "Update Test Types";
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD.Properties.Resources.closeBlack32;
            this.btnClose.Location = new System.Drawing.Point(519, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(31, 31);
            this.btnClose.TabIndex = 30;
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblManageUpdateTestTypes
            // 
            this.lblManageUpdateTestTypes.AutoSize = true;
            this.lblManageUpdateTestTypes.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageUpdateTestTypes.ForeColor = System.Drawing.Color.Firebrick;
            this.lblManageUpdateTestTypes.Location = new System.Drawing.Point(110, 62);
            this.lblManageUpdateTestTypes.Name = "lblManageUpdateTestTypes";
            this.lblManageUpdateTestTypes.Size = new System.Drawing.Size(332, 41);
            this.lblManageUpdateTestTypes.TabIndex = 50;
            this.lblManageUpdateTestTypes.Text = "Update Test Types";
            // 
            // txtTestTypeFees
            // 
            this.txtTestTypeFees.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtTestTypeFees.Location = new System.Drawing.Point(190, 362);
            this.txtTestTypeFees.Name = "txtTestTypeFees";
            this.txtTestTypeFees.Size = new System.Drawing.Size(340, 28);
            this.txtTestTypeFees.TabIndex = 67;
            this.txtTestTypeFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtTestTypeFees_Validating);
            // 
            // txtTestTypeTitle
            // 
            this.txtTestTypeTitle.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtTestTypeTitle.Location = new System.Drawing.Point(190, 183);
            this.txtTestTypeTitle.Name = "txtTestTypeTitle";
            this.txtTestTypeTitle.Size = new System.Drawing.Size(340, 28);
            this.txtTestTypeTitle.TabIndex = 66;
            this.txtTestTypeTitle.Validating += new System.ComponentModel.CancelEventHandler(this.txtTestTypeTitle_Validating);
            // 
            // pbTestTypeFees
            // 
            this.pbTestTypeFees.Image = global::DVLD.Properties.Resources.money_32;
            this.pbTestTypeFees.Location = new System.Drawing.Point(141, 362);
            this.pbTestTypeFees.Name = "pbTestTypeFees";
            this.pbTestTypeFees.Size = new System.Drawing.Size(31, 29);
            this.pbTestTypeFees.TabIndex = 65;
            this.pbTestTypeFees.TabStop = false;
            // 
            // pbTestTypeTitle
            // 
            this.pbTestTypeTitle.Image = global::DVLD.Properties.Resources.ApplicationTitle;
            this.pbTestTypeTitle.Location = new System.Drawing.Point(141, 183);
            this.pbTestTypeTitle.Name = "pbTestTypeTitle";
            this.pbTestTypeTitle.Size = new System.Drawing.Size(31, 29);
            this.pbTestTypeTitle.TabIndex = 64;
            this.pbTestTypeTitle.TabStop = false;
            // 
            // lblTestTypeID
            // 
            this.lblTestTypeID.AutoSize = true;
            this.lblTestTypeID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTestTypeID.Location = new System.Drawing.Point(186, 139);
            this.lblTestTypeID.Name = "lblTestTypeID";
            this.lblTestTypeID.Size = new System.Drawing.Size(40, 21);
            this.lblTestTypeID.TabIndex = 63;
            this.lblTestTypeID.Text = "???";
            // 
            // lblFees
            // 
            this.lblFees.AutoSize = true;
            this.lblFees.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFees.Location = new System.Drawing.Point(70, 362);
            this.lblFees.Name = "lblFees";
            this.lblFees.Size = new System.Drawing.Size(55, 21);
            this.lblFees.TabIndex = 62;
            this.lblFees.Text = "Fees:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(73, 187);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(53, 21);
            this.lblTitle.TabIndex = 61;
            this.lblTitle.Text = "Title:";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(89, 139);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(37, 21);
            this.lblID.TabIndex = 60;
            this.lblID.Text = "ID:";
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::DVLD.Properties.Resources.Save_32;
            this.btnSave.Location = new System.Drawing.Point(402, 397);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(128, 39);
            this.btnSave.TabIndex = 59;
            this.btnSave.Text = "Save";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose1
            // 
            this.btnClose1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnClose1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose1.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose1.Location = new System.Drawing.Point(268, 397);
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.Size = new System.Drawing.Size(128, 38);
            this.btnClose1.TabIndex = 58;
            this.btnClose1.Text = "Close";
            this.btnClose1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose1.UseVisualStyleBackColor = true;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 235);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 21);
            this.label1.TabIndex = 68;
            this.label1.Text = "Description:";
            // 
            // pbTestTypeDescription
            // 
            this.pbTestTypeDescription.Image = global::DVLD.Properties.Resources.ApplicationTitle;
            this.pbTestTypeDescription.Location = new System.Drawing.Point(141, 235);
            this.pbTestTypeDescription.Name = "pbTestTypeDescription";
            this.pbTestTypeDescription.Size = new System.Drawing.Size(31, 29);
            this.pbTestTypeDescription.TabIndex = 69;
            this.pbTestTypeDescription.TabStop = false;
            // 
            // txtTestTypeDescription
            // 
            this.txtTestTypeDescription.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtTestTypeDescription.Location = new System.Drawing.Point(190, 234);
            this.txtTestTypeDescription.Multiline = true;
            this.txtTestTypeDescription.Name = "txtTestTypeDescription";
            this.txtTestTypeDescription.Size = new System.Drawing.Size(340, 109);
            this.txtTestTypeDescription.TabIndex = 70;
            this.txtTestTypeDescription.Validating += new System.ComponentModel.CancelEventHandler(this.txtTestTypeDescription_Validating);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD.Properties.Resources.Number_32;
            this.pictureBox1.Location = new System.Drawing.Point(141, 132);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(31, 28);
            this.pictureBox1.TabIndex = 71;
            this.pictureBox1.TabStop = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmEditTestTypes
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(553, 464);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtTestTypeDescription);
            this.Controls.Add(this.pbTestTypeDescription);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTestTypeFees);
            this.Controls.Add(this.txtTestTypeTitle);
            this.Controls.Add(this.pbTestTypeFees);
            this.Controls.Add(this.pbTestTypeTitle);
            this.Controls.Add(this.lblTestTypeID);
            this.Controls.Add(this.lblFees);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.lblManageUpdateTestTypes);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblUpdateTestTypes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmEditTestTypes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmEditApplicationTestTypes";
            this.Load += new System.EventHandler(this.frmEditApplicationTestTypes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypeFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypeTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypeDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUpdateTestTypes;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblManageUpdateTestTypes;
        private System.Windows.Forms.TextBox txtTestTypeFees;
        private System.Windows.Forms.TextBox txtTestTypeTitle;
        private System.Windows.Forms.PictureBox pbTestTypeFees;
        private System.Windows.Forms.PictureBox pbTestTypeTitle;
        private System.Windows.Forms.Label lblTestTypeID;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbTestTypeDescription;
        private System.Windows.Forms.TextBox txtTestTypeDescription;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}