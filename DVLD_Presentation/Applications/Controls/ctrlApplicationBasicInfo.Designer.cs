namespace DVLD.Applications.Controls
{
    partial class ctrlApplicationBasicInfo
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
            this.gbApplicationBasicInfo = new System.Windows.Forms.GroupBox();
            this.llViewPersonInfo = new System.Windows.Forms.LinkLabel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.lblStatusDate = new System.Windows.Forms.Label();
            this.StatusDate = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.Date = new System.Windows.Forms.Label();
            this.lblApplicat = new System.Windows.Forms.Label();
            this.pbApplicat = new System.Windows.Forms.PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.lblApplicationType = new System.Windows.Forms.Label();
            this.pbApplicationType = new System.Windows.Forms.PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.pbApplicationFees = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pbApplicationStatus = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.pbApplicationID = new System.Windows.Forms.PictureBox();
            this.ID = new System.Windows.Forms.Label();
            this.gbApplicationBasicInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationID)).BeginInit();
            this.SuspendLayout();
            // 
            // gbApplicationBasicInfo
            // 
            this.gbApplicationBasicInfo.Controls.Add(this.llViewPersonInfo);
            this.gbApplicationBasicInfo.Controls.Add(this.pictureBox2);
            this.gbApplicationBasicInfo.Controls.Add(this.lblCreatedBy);
            this.gbApplicationBasicInfo.Controls.Add(this.pictureBox1);
            this.gbApplicationBasicInfo.Controls.Add(this.CreatedBy);
            this.gbApplicationBasicInfo.Controls.Add(this.lblStatusDate);
            this.gbApplicationBasicInfo.Controls.Add(this.StatusDate);
            this.gbApplicationBasicInfo.Controls.Add(this.lblDate);
            this.gbApplicationBasicInfo.Controls.Add(this.pictureBox3);
            this.gbApplicationBasicInfo.Controls.Add(this.Date);
            this.gbApplicationBasicInfo.Controls.Add(this.lblApplicat);
            this.gbApplicationBasicInfo.Controls.Add(this.pbApplicat);
            this.gbApplicationBasicInfo.Controls.Add(this.label10);
            this.gbApplicationBasicInfo.Controls.Add(this.lblApplicationType);
            this.gbApplicationBasicInfo.Controls.Add(this.pbApplicationType);
            this.gbApplicationBasicInfo.Controls.Add(this.label9);
            this.gbApplicationBasicInfo.Controls.Add(this.lblFees);
            this.gbApplicationBasicInfo.Controls.Add(this.pbApplicationFees);
            this.gbApplicationBasicInfo.Controls.Add(this.label7);
            this.gbApplicationBasicInfo.Controls.Add(this.lblStatus);
            this.gbApplicationBasicInfo.Controls.Add(this.pbApplicationStatus);
            this.gbApplicationBasicInfo.Controls.Add(this.label8);
            this.gbApplicationBasicInfo.Controls.Add(this.lblApplicationID);
            this.gbApplicationBasicInfo.Controls.Add(this.pbApplicationID);
            this.gbApplicationBasicInfo.Controls.Add(this.ID);
            this.gbApplicationBasicInfo.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gbApplicationBasicInfo.Location = new System.Drawing.Point(3, 3);
            this.gbApplicationBasicInfo.Name = "gbApplicationBasicInfo";
            this.gbApplicationBasicInfo.Size = new System.Drawing.Size(940, 226);
            this.gbApplicationBasicInfo.TabIndex = 2;
            this.gbApplicationBasicInfo.TabStop = false;
            this.gbApplicationBasicInfo.Text = "Application Basic Info";
            // 
            // llViewPersonInfo
            // 
            this.llViewPersonInfo.AutoSize = true;
            this.llViewPersonInfo.Font = new System.Drawing.Font("Tahoma", 10F);
            this.llViewPersonInfo.Location = new System.Drawing.Point(757, 191);
            this.llViewPersonInfo.Name = "llViewPersonInfo";
            this.llViewPersonInfo.Size = new System.Drawing.Size(135, 21);
            this.llViewPersonInfo.TabIndex = 121;
            this.llViewPersonInfo.TabStop = true;
            this.llViewPersonInfo.Text = "View Person Info";
            this.llViewPersonInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llViewPersonInfo_LinkClicked);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pictureBox2.Location = new System.Drawing.Point(760, 68);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(32, 32);
            this.pictureBox2.TabIndex = 120;
            this.pictureBox2.TabStop = false;
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblCreatedBy.Location = new System.Drawing.Point(797, 112);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(56, 21);
            this.lblCreatedBy.TabIndex = 119;
            this.lblCreatedBy.Text = "[???]";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD.Properties.Resources.User_32__2;
            this.pictureBox1.Location = new System.Drawing.Point(759, 106);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 32);
            this.pictureBox1.TabIndex = 118;
            this.pictureBox1.TabStop = false;
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.CreatedBy.Location = new System.Drawing.Point(644, 117);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(109, 21);
            this.CreatedBy.TabIndex = 117;
            this.CreatedBy.Text = "Created By:";
            // 
            // lblStatusDate
            // 
            this.lblStatusDate.AutoSize = true;
            this.lblStatusDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusDate.Location = new System.Drawing.Point(797, 74);
            this.lblStatusDate.Name = "lblStatusDate";
            this.lblStatusDate.Size = new System.Drawing.Size(126, 21);
            this.lblStatusDate.TabIndex = 116;
            this.lblStatusDate.Text = "[??/??/????]";
            // 
            // StatusDate
            // 
            this.StatusDate.AutoSize = true;
            this.StatusDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.StatusDate.Location = new System.Drawing.Point(638, 74);
            this.StatusDate.Name = "StatusDate";
            this.StatusDate.Size = new System.Drawing.Size(116, 21);
            this.StatusDate.TabIndex = 114;
            this.StatusDate.Text = "Status Date:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(796, 38);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(126, 21);
            this.lblDate.TabIndex = 113;
            this.lblDate.Text = "[??/??/????]";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.pictureBox3.Location = new System.Drawing.Point(759, 30);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 32);
            this.pictureBox3.TabIndex = 112;
            this.pictureBox3.TabStop = false;
            // 
            // Date
            // 
            this.Date.AutoSize = true;
            this.Date.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.Date.Location = new System.Drawing.Point(698, 38);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(56, 21);
            this.Date.TabIndex = 111;
            this.Date.Text = "Date:";
            // 
            // lblApplicat
            // 
            this.lblApplicat.AutoSize = true;
            this.lblApplicat.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblApplicat.Location = new System.Drawing.Point(159, 188);
            this.lblApplicat.Name = "lblApplicat";
            this.lblApplicat.Size = new System.Drawing.Size(56, 21);
            this.lblApplicat.TabIndex = 110;
            this.lblApplicat.Text = "[???]";
            // 
            // pbApplicat
            // 
            this.pbApplicat.Image = global::DVLD.Properties.Resources.Person_32;
            this.pbApplicat.Location = new System.Drawing.Point(121, 182);
            this.pbApplicat.Name = "pbApplicat";
            this.pbApplicat.Size = new System.Drawing.Size(32, 32);
            this.pbApplicat.TabIndex = 109;
            this.pbApplicat.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(20, 188);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 21);
            this.label10.TabIndex = 108;
            this.label10.Text = "Applicant:";
            // 
            // lblApplicationType
            // 
            this.lblApplicationType.AutoSize = true;
            this.lblApplicationType.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblApplicationType.Location = new System.Drawing.Point(159, 150);
            this.lblApplicationType.Name = "lblApplicationType";
            this.lblApplicationType.Size = new System.Drawing.Size(56, 21);
            this.lblApplicationType.TabIndex = 107;
            this.lblApplicationType.Text = "[???]";
            // 
            // pbApplicationType
            // 
            this.pbApplicationType.Image = global::DVLD.Properties.Resources.ApplicationType;
            this.pbApplicationType.Location = new System.Drawing.Point(121, 144);
            this.pbApplicationType.Name = "pbApplicationType";
            this.pbApplicationType.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationType.TabIndex = 106;
            this.pbApplicationType.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(60, 150);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 21);
            this.label9.TabIndex = 105;
            this.label9.Text = "Type:";
            // 
            // lblFees
            // 
            this.lblFees.AutoSize = true;
            this.lblFees.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblFees.Location = new System.Drawing.Point(159, 112);
            this.lblFees.Name = "lblFees";
            this.lblFees.Size = new System.Drawing.Size(59, 21);
            this.lblFees.TabIndex = 104;
            this.lblFees.Text = "[$$$]";
            // 
            // pbApplicationFees
            // 
            this.pbApplicationFees.Image = global::DVLD.Properties.Resources.money_321;
            this.pbApplicationFees.Location = new System.Drawing.Point(121, 106);
            this.pbApplicationFees.Name = "pbApplicationFees";
            this.pbApplicationFees.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationFees.TabIndex = 103;
            this.pbApplicationFees.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(60, 112);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 21);
            this.label7.TabIndex = 102;
            this.label7.Text = "Fees:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(159, 74);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(56, 21);
            this.lblStatus.TabIndex = 101;
            this.lblStatus.Text = "[???]";
            // 
            // pbApplicationStatus
            // 
            this.pbApplicationStatus.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbApplicationStatus.Location = new System.Drawing.Point(121, 68);
            this.pbApplicationStatus.Name = "pbApplicationStatus";
            this.pbApplicationStatus.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationStatus.TabIndex = 100;
            this.pbApplicationStatus.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(44, 74);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(71, 21);
            this.label8.TabIndex = 99;
            this.label8.Text = "Status:";
            // 
            // lblApplicationID
            // 
            this.lblApplicationID.AutoSize = true;
            this.lblApplicationID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblApplicationID.Location = new System.Drawing.Point(158, 38);
            this.lblApplicationID.Name = "lblApplicationID";
            this.lblApplicationID.Size = new System.Drawing.Size(56, 21);
            this.lblApplicationID.TabIndex = 92;
            this.lblApplicationID.Text = "[???]";
            // 
            // pbApplicationID
            // 
            this.pbApplicationID.Image = global::DVLD.Properties.Resources.Number_32;
            this.pbApplicationID.Location = new System.Drawing.Point(121, 30);
            this.pbApplicationID.Name = "pbApplicationID";
            this.pbApplicationID.Size = new System.Drawing.Size(32, 32);
            this.pbApplicationID.TabIndex = 91;
            this.pbApplicationID.TabStop = false;
            // 
            // ID
            // 
            this.ID.AutoSize = true;
            this.ID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.ID.Location = new System.Drawing.Point(78, 38);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(37, 21);
            this.ID.TabIndex = 0;
            this.ID.Text = "ID:";
            // 
            // ctrlApplicationBasicInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Controls.Add(this.gbApplicationBasicInfo);
            this.Name = "ctrlApplicationBasicInfo";
            this.Size = new System.Drawing.Size(948, 232);
            this.gbApplicationBasicInfo.ResumeLayout(false);
            this.gbApplicationBasicInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbApplicationID)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbApplicationBasicInfo;
        private System.Windows.Forms.LinkLabel llViewPersonInfo;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label CreatedBy;
        private System.Windows.Forms.Label lblStatusDate;
        private System.Windows.Forms.Label StatusDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label Date;
        private System.Windows.Forms.Label lblApplicat;
        private System.Windows.Forms.PictureBox pbApplicat;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblApplicationType;
        private System.Windows.Forms.PictureBox pbApplicationType;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.PictureBox pbApplicationFees;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.PictureBox pbApplicationStatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.PictureBox pbApplicationID;
        private System.Windows.Forms.Label ID;
    }
}
