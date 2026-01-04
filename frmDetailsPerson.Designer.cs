namespace DVLD__Project
{
    partial class DetailsPerson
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
            PersonBusinessLayer.clsPerson clsPerson1 = new PersonBusinessLayer.clsPerson();
            this.la = new System.Windows.Forms.Label();
            this.ctrPersonDetails1 = new DVLD__Project.ctrPersonDetails();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // la
            // 
            this.la.AutoSize = true;
            this.la.Font = new System.Drawing.Font("Cooper Black", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.la.ForeColor = System.Drawing.Color.Red;
            this.la.Location = new System.Drawing.Point(266, 40);
            this.la.Name = "la";
            this.la.Size = new System.Drawing.Size(274, 40);
            this.la.TabIndex = 1;
            this.la.Text = "Person Details";
            // 
            // ctrPersonDetails1
            // 
            this.ctrPersonDetails1.Location = new System.Drawing.Point(6, 102);
            this.ctrPersonDetails1.Name = "ctrPersonDetails1";
            clsPerson1.Address = "";
            clsPerson1.DateOfBirth = new System.DateTime(2025, 3, 13, 16, 55, 27, 654);
            clsPerson1.Email = "";
            clsPerson1.FirstName = "";
            clsPerson1.Gendor = ((short)(0));
            clsPerson1.ImagePath = "";
            clsPerson1.LastName = "";
            clsPerson1.NationalityCountryID = -1;
            clsPerson1.NationalNumber = "";
            clsPerson1.PersonID = -1;
            clsPerson1.Phone = "";
            clsPerson1.SecondName = "";
            clsPerson1.ThirdName = "";
            this.ctrPersonDetails1.PersonData = clsPerson1;
            this.ctrPersonDetails1.Size = new System.Drawing.Size(840, 345);
            this.ctrPersonDetails1.TabIndex = 2;
            this.ctrPersonDetails1.Load += new System.EventHandler(this.ctrPersonDetails1_Load_1);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD__Project.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(706, 453);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(121, 36);
            this.btnClose.TabIndex = 35;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // DetailsPerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(858, 502);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrPersonDetails1);
            this.Controls.Add(this.la);
            this.Name = "DetailsPerson";
            this.Text = "frmDetailsPerson";
            this.Load += new System.EventHandler(this.frmDetailsPerson_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label la;
        private ctrPersonDetails ctrPersonDetails1;
        private System.Windows.Forms.Button btnClose;
    }
}