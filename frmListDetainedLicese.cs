using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DetainLicenseBusinessLayer;
using UserBusinessLayer;
using ApplicationsBusinessLayer;
using LIcenseBusinessLayer;
using PersonBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;

namespace DVLD__Project
{
    public partial class frmListDetainedLicese : Form
    {
        clsUser _User = new clsUser();
        public frmListDetainedLicese(clsUser User)
        {
            InitializeComponent();
            _User = User;
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DgvRowsCount(DataGridView dgv)
        {
            int rowCount = dgv.Rows.Count;
            if (dgv.AllowUserToAddRows)
            {
                if (rowCount > 0)
                    rowCount--;
            }
            lbCountRecord.Text = rowCount.ToString();

        }
        private void frmListDetainedLicese_Load(object sender, EventArgs e)
        {
            dgvListDetainedLicense.DataSource = clsDetainLicense.GetAllLicenseDetained();
            DgvRowsCount(dgvListDetainedLicense);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm = new frmReleaseLicense(_User);
                frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense(_User);
            frm.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPerson Person = clsPerson.FindPersonByID(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID((int)dgvListDetainedLicense.CurrentRow.Cells[1].Value).ApplicationID).ApplicantPersonID);
            DetailsPerson frm = new DetailsPerson(Person);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicenseInfo frm = new ShowLicenseInfo(clsLicense.FindLicenseByLicenseID((int)dgvListDetainedLicense.CurrentRow.Cells[1].Value).ApplicationID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPerson Person = clsPerson.FindPersonByID(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID((int)dgvListDetainedLicense.CurrentRow.Cells[1].Value).ApplicationID).ApplicantPersonID);

            frmLicenseHistory frm = new frmLicenseHistory(Person.PersonID);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
           
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (clsDetainLicense.IsFoundLicenseDetained((int)dgvListDetainedLicense.CurrentRow.Cells[1].Value))
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = true;

            }
            else
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = false;

            }
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm = new frmReleaseLicense(_User);
            frm.LicenseID= (int)dgvListDetainedLicense.CurrentRow.Cells[1].Value;
            frm.ShowDialog();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if(txtFilter.Text!="")
            {
                dgvListDetainedLicense.DataSource = clsDetainLicense.FilterDetainedLicense(cbFilter.Text,txtFilter.Text);
            }
            else
            {
                dgvListDetainedLicense.DataSource = clsDetainLicense.GetAllLicenseDetained();
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.SelectedIndex==0)
            {
                txtFilter.Visible = false;

            }
            else
            {
                txtFilter.Visible = true;
            }
        }
    }
}
