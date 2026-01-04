namespace DVLD__Project
{
    partial class frmAppoitnmentsTests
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
            this.lbTestName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvAppointmentDate = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctrApplicationInfo1 = new DVLD__Project.ctrApplicationInfo();
            this.btnClose = new System.Windows.Forms.Button();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            this.pbTestPhoto = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentDate)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTestName
            // 
            this.lbTestName.AutoSize = true;
            this.lbTestName.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTestName.ForeColor = System.Drawing.Color.Red;
            this.lbTestName.Location = new System.Drawing.Point(143, 121);
            this.lbTestName.Name = "lbTestName";
            this.lbTestName.Size = new System.Drawing.Size(418, 32);
            this.lbTestName.TabIndex = 50;
            this.lbTestName.Text = "Visison Test Appointments";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gadugi", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(13, 554);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 21);
            this.label1.TabIndex = 52;
            this.label1.Text = "Appointments";
            // 
            // dgvAppointmentDate
            // 
            this.dgvAppointmentDate.AllowUserToAddRows = false;
            this.dgvAppointmentDate.AllowUserToDeleteRows = false;
            this.dgvAppointmentDate.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvAppointmentDate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointmentDate.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvAppointmentDate.Location = new System.Drawing.Point(17, 599);
            this.dgvAppointmentDate.Name = "dgvAppointmentDate";
            this.dgvAppointmentDate.ReadOnly = true;
            this.dgvAppointmentDate.Size = new System.Drawing.Size(752, 182);
            this.dgvAppointmentDate.TabIndex = 54;
            this.dgvAppointmentDate.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.takeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 70);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // ctrApplicationInfo1
            // 
            this.ctrApplicationInfo1.LocalDrivingLicenseID = -1;
            this.ctrApplicationInfo1.Location = new System.Drawing.Point(12, 187);
            this.ctrApplicationInfo1.Name = "ctrApplicationInfo1";
            this.ctrApplicationInfo1.Size = new System.Drawing.Size(765, 360);
            this.ctrApplicationInfo1.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClose.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F);
            this.btnClose.Image = global::DVLD__Project.Properties.Resources.Close_321;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(652, 787);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 39);
            this.btnClose.TabIndex = 55;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD__Project.Properties.Resources.edit_32;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // takeTestToolStripMenuItem
            // 
            this.takeTestToolStripMenuItem.Image = global::DVLD__Project.Properties.Resources.Test_32;
            this.takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            this.takeTestToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.takeTestToolStripMenuItem.Text = "Take Test";
            this.takeTestToolStripMenuItem.Click += new System.EventHandler(this.takeTestToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.Image = global::DVLD__Project.Properties.Resources.AddAppointment_32;
            this.button1.Location = new System.Drawing.Point(724, 545);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(45, 42);
            this.button1.TabIndex = 53;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pbTestPhoto
            // 
            this.pbTestPhoto.Image = global::DVLD__Project.Properties.Resources.driving_test_512;
            this.pbTestPhoto.Location = new System.Drawing.Point(236, 44);
            this.pbTestPhoto.Name = "pbTestPhoto";
            this.pbTestPhoto.Size = new System.Drawing.Size(208, 74);
            this.pbTestPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTestPhoto.TabIndex = 51;
            this.pbTestPhoto.TabStop = false;
            // 
            // frmAppoitnmentsTests
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(781, 831);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvAppointmentDate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbTestPhoto);
            this.Controls.Add(this.lbTestName);
            this.Controls.Add(this.ctrApplicationInfo1);
            this.Name = "frmAppoitnmentsTests";
            this.Text = "frmSechdueTests";
            this.Load += new System.EventHandler(this.frmAppoitnmentsTests_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentDate)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbTestPhoto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrApplicationInfo ctrApplicationInfo1;
        private System.Windows.Forms.Label lbTestName;
        private System.Windows.Forms.PictureBox pbTestPhoto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvAppointmentDate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem takeTestToolStripMenuItem;
    }
}