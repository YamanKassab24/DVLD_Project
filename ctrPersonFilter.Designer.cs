namespace DVLD__Project
{
    partial class ctrPersonFilter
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
            this.gbFind = new System.Windows.Forms.GroupBox();
            this.btnAddNewPerson = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtFilterPerson = new System.Windows.Forms.TextBox();
            this.cbFilterPerson = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ctrPersonDetails1 = new DVLD__Project.ctrPersonDetails();
            this.gbFind.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbFind
            // 
            this.gbFind.Controls.Add(this.btnAddNewPerson);
            this.gbFind.Controls.Add(this.btnSearch);
            this.gbFind.Controls.Add(this.txtFilterPerson);
            this.gbFind.Controls.Add(this.cbFilterPerson);
            this.gbFind.Controls.Add(this.label4);
            this.gbFind.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFind.Location = new System.Drawing.Point(6, 25);
            this.gbFind.Name = "gbFind";
            this.gbFind.Size = new System.Drawing.Size(818, 70);
            this.gbFind.TabIndex = 1;
            this.gbFind.TabStop = false;
            this.gbFind.Text = "Filter";
            this.gbFind.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnAddNewPerson
            // 
            this.btnAddNewPerson.Image = global::DVLD__Project.Properties.Resources.AddPerson_322;
            this.btnAddNewPerson.Location = new System.Drawing.Point(551, 19);
            this.btnAddNewPerson.Name = "btnAddNewPerson";
            this.btnAddNewPerson.Size = new System.Drawing.Size(40, 35);
            this.btnAddNewPerson.TabIndex = 14;
            this.btnAddNewPerson.UseVisualStyleBackColor = true;
            this.btnAddNewPerson.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Image = global::DVLD__Project.Properties.Resources.SearchPerson;
            this.btnSearch.Location = new System.Drawing.Point(505, 19);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(40, 35);
            this.btnSearch.TabIndex = 13;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtFilterPerson
            // 
            this.txtFilterPerson.Location = new System.Drawing.Point(300, 28);
            this.txtFilterPerson.Name = "txtFilterPerson";
            this.txtFilterPerson.Size = new System.Drawing.Size(183, 23);
            this.txtFilterPerson.TabIndex = 12;
            this.txtFilterPerson.Visible = false;
            this.txtFilterPerson.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // cbFilterPerson
            // 
            this.cbFilterPerson.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cbFilterPerson.DisplayMember = "None";
            this.cbFilterPerson.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilterPerson.FormattingEnabled = true;
            this.cbFilterPerson.Items.AddRange(new object[] {
            "None",
            "PersonID",
            "NationalNo",
            "FirstName",
            "SecondName",
            "ThirdName",
            "LastName",
            "Phone",
            "Email"});
            this.cbFilterPerson.Location = new System.Drawing.Point(107, 28);
            this.cbFilterPerson.Name = "cbFilterPerson";
            this.cbFilterPerson.Size = new System.Drawing.Size(187, 26);
            this.cbFilterPerson.TabIndex = 11;
            this.cbFilterPerson.Text = "None";
            this.cbFilterPerson.SelectedIndexChanged += new System.EventHandler(this.cbFilterPerson_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(22, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 19);
            this.label4.TabIndex = 10;
            this.label4.Text = "Find By :";
            // 
            // ctrPersonDetails1
            // 
            this.ctrPersonDetails1.Location = new System.Drawing.Point(9, 101);
            this.ctrPersonDetails1.Name = "ctrPersonDetails1";
            this.ctrPersonDetails1.PersonData = null;
            this.ctrPersonDetails1.Size = new System.Drawing.Size(839, 426);
            this.ctrPersonDetails1.TabIndex = 0;
            // 
            // ctrPersonFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbFind);
            this.Controls.Add(this.ctrPersonDetails1);
            this.Name = "ctrPersonFilter";
            this.Size = new System.Drawing.Size(848, 443);
            this.Load += new System.EventHandler(this.ctrPersonFilter_Load);
            this.gbFind.ResumeLayout(false);
            this.gbFind.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrPersonDetails ctrPersonDetails1;
        private System.Windows.Forms.GroupBox gbFind;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtFilterPerson;
        private System.Windows.Forms.ComboBox cbFilterPerson;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAddNewPerson;
    }
}
