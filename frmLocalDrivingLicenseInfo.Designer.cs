namespace DVLD__Project
{
    partial class frmLocalDrivingLicenseInfo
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
            this.lbApplicationStatue = new System.Windows.Forms.Label();
            this.ctrApplicationInfo1 = new DVLD__Project.ctrApplicationInfo();
            this.SuspendLayout();
            // 
            // lbApplicationStatue
            // 
            this.lbApplicationStatue.AutoSize = true;
            this.lbApplicationStatue.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbApplicationStatue.ForeColor = System.Drawing.Color.Red;
            this.lbApplicationStatue.Location = new System.Drawing.Point(118, 9);
            this.lbApplicationStatue.Name = "lbApplicationStatue";
            this.lbApplicationStatue.Size = new System.Drawing.Size(595, 32);
            this.lbApplicationStatue.TabIndex = 50;
            this.lbApplicationStatue.Text = " Local Driving License Application Info";
            // 
            // ctrApplicationInfo1
            // 
            this.ctrApplicationInfo1.LocalDrivingLicenseID = 0;
            this.ctrApplicationInfo1.Location = new System.Drawing.Point(12, 71);
            this.ctrApplicationInfo1.Name = "ctrApplicationInfo1";
            this.ctrApplicationInfo1.Size = new System.Drawing.Size(765, 360);
            this.ctrApplicationInfo1.TabIndex = 51;
            // 
            // frmLocalDrivingLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 435);
            this.Controls.Add(this.ctrApplicationInfo1);
            this.Controls.Add(this.lbApplicationStatue);
            this.Name = "frmLocalDrivingLicenseInfo";
            this.Text = "frmLocalDrivingLicenseInfo";
            this.Load += new System.EventHandler(this.frmLocalDrivingLicenseInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbApplicationStatue;
        private ctrApplicationInfo ctrApplicationInfo1;
    }
}