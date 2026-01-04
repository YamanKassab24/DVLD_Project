using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InternationalLicenseApplicationBusinessLayer;
using PersonBusinessLayer;
using ApplicationsBusinessLayer;
using UserBusinessLayer;

namespace DVLD__Project
{
    public partial class frmManageInternationalLicenses : Form
    {
        clsUser _User = new clsUser();
        public frmManageInternationalLicenses( clsUser User)
        {
            InitializeComponent();
            _User = User;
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
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageInternationalLicenses_Load(object sender, EventArgs e)
        {
            dgvInternationalDrivingLicenseApplications.DataSource = clsInternationalApplications.GetAllInternationalLicensesApplications();
            DgvRowsCount(dgvInternationalDrivingLicenseApplications);
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter .SelectedIndex==0)
            {
                txtFilter.Visible = false;
            }
            else
            {
                txtFilter.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication(_User);
            frm.ShowDialog();
            dgvInternationalDrivingLicenseApplications.DataSource = clsInternationalApplications.GetAllInternationalLicensesApplications();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilter.SelectedIndex!=5)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;

                }
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if(txtFilter.Text !="")
            {
                dgvInternationalDrivingLicenseApplications.DataSource = clsInternationalApplications.FilterInternationalLicense(cbFilter.Text, txtFilter.Text) ;

            }
            else
            {
                dgvInternationalDrivingLicenseApplications.DataSource = clsInternationalApplications.GetAllInternationalLicensesApplications();

            }
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DetailsPerson frm = new DetailsPerson(clsPerson.FindPersonByID(clsApplicationBusinessLayer.FinApplicationByID(clsInternationalApplications.Find((int)dgvInternationalDrivingLicenseApplications.CurrentRow.Cells[0].Value).ApplicationID).ApplicantPersonID));
            frm.ShowDialog();
        }

        private void showLicenseDeteailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationaDriverInfo frm = new frmInternationaDriverInfo((int)dgvInternationalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showPersonLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsPerson.FindPersonByID(clsApplicationBusinessLayer.FinApplicationByID(clsInternationalApplications.Find((int)dgvInternationalDrivingLicenseApplications.CurrentRow.Cells[0].Value).ApplicationID).ApplicantPersonID).PersonID);
            frm.ShowDialog();
        }
    }
}
