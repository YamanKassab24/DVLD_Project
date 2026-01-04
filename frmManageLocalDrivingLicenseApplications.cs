using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserBusinessLayer;
using ApplicationsBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using System.Data;
using TestAppointmentsBussinessLayer;
using TestBussinessLayer;
namespace DVLD__Project
{
    public partial class frmManageLocalDrivingLicenseApplications : Form
    {
        clsUser _User = new clsUser();
        public frmManageLocalDrivingLicenseApplications(clsUser User)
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
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            
            if (txtFilter.Text != "")
            {
                if(cbFilter.SelectedIndex==1)
                {
                    dgvLocalDrivingLicenseApplications.DataSource = clsLocalDrivingLicenseApplications.FilterLocalDrivingInfo("LocalDrivingLicenseApplicationID", txtFilter.Text);
                    DgvRowsCount(dgvLocalDrivingLicenseApplications);
                }
                else
                {
                    dgvLocalDrivingLicenseApplications.DataSource = clsLocalDrivingLicenseApplications.FilterLocalDrivingInfo(cbFilter.Text, txtFilter.Text);
                    DgvRowsCount(dgvLocalDrivingLicenseApplications);
                }
              
            }
            else
            {
                dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();
                DgvRowsCount(dgvLocalDrivingLicenseApplications);

            }
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.SelectedIndex==1)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;

                }
            }
        }

        private void frmManageLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();
            DgvRowsCount(dgvLocalDrivingLicenseApplications);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApplication frm = new frmNewLocalDrivingLicenseApplication(_User,-1);
            frm.ShowDialog();
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApplication frm  = new frmNewLocalDrivingLicenseApplication(_User,(int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();

        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Application = clsLocalDrivingLicenseApplications.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value).ApplicationID;
            clsApplicationBusinessLayer.UpdateStatusApplication(Application,2);
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();
        }

        private void scToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseInfo frm = new frmLocalDrivingLicenseInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value) ;
            frm.ShowDialog();
        }

        private void sechduleVisionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAppoitnmentsTests frm = new frmAppoitnmentsTests((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,_User);
            frm.ShowDialog();
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvLocalDrivingLicenseApplications.SelectedRows.Count > 0)
            {
                var selectedRow = dgvLocalDrivingLicenseApplications.SelectedRows[0];
                int cellValue = (int)selectedRow.Cells["PassedTestCount"].Value;
                string Status = (string)selectedRow.Cells["Status"].Value;


                if (cellValue == 0)
                {
                    sechduleTestToolStripMenuItem.Enabled = true;
                    sechduleVisionToolStripMenuItem.Enabled = true;
                    sechduleWrittenToolStripMenuItem.Enabled = false;
                    sechduleStreetToolStripMenuItem1.Enabled = false;

                }
                else if (cellValue == 1)
                {
                    sechduleTestToolStripMenuItem.Enabled = true;
                    sechduleVisionToolStripMenuItem.Enabled = false;
                    sechduleWrittenToolStripMenuItem.Enabled = true;
                    sechduleStreetToolStripMenuItem1.Enabled = false;
                }
                else if (cellValue == 2)
                {
                    sechduleTestToolStripMenuItem.Enabled = true;
                    sechduleVisionToolStripMenuItem.Enabled = false;
                    sechduleWrittenToolStripMenuItem.Enabled = false;
                    sechduleStreetToolStripMenuItem1.Enabled = true;
                }
               
                else if (cellValue == 3)
                {
                    sechduleTestToolStripMenuItem.Enabled = false;
                    issueDrivingToolStripMenuItem.Enabled = true;
                }
                else
                {
                    sechduleTestToolStripMenuItem.Enabled = false;
                    issueDrivingToolStripMenuItem.Enabled = false;
                }

                if(Status =="Completed")
                {
                    updateToolStripMenuItem.Enabled = false;
                    DeletetoolStripMenuItem1.Enabled = false;
                    cancelToolStripMenuItem.Enabled = false;
                    sechduleTestToolStripMenuItem.Enabled = false;
                    issueDrivingToolStripMenuItem.Enabled = false;
                    showLicenseToolStripMenuItem.Enabled = true;
                }
                else
                {

                    updateToolStripMenuItem.Enabled = true;
                    DeletetoolStripMenuItem1.Enabled =true;

                    cancelToolStripMenuItem.Enabled = true;
                    sechduleTestToolStripMenuItem.Enabled = true;
                    if (cellValue == 3)
                    {
                        issueDrivingToolStripMenuItem.Enabled = true;

                    }
                    showLicenseToolStripMenuItem.Enabled = false;


                   

                }

            }
            else
            {

                e.Cancel = true;
            }


        }

        private void sechduleWrittenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAppoitnmentsTests frm = new frmAppoitnmentsTests((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,_User,2);
            frm.ShowDialog();
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();

        }

        private void sechduleStreetToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAppoitnmentsTests frm = new frmAppoitnmentsTests((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,_User,3);
            frm.ShowDialog();
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();

        }

        private void dgvLocalDrivingLicenseApplications_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitTestInfo = dgvLocalDrivingLicenseApplications.HitTest(e.X, e.Y);
                if (hitTestInfo.RowIndex >= 0)
                {
                    dgvLocalDrivingLicenseApplications.ClearSelection();
                    dgvLocalDrivingLicenseApplications.Rows[hitTestInfo.RowIndex].Selected = true;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicenseInfo frm = new ShowLicenseInfo(clsLocalDrivingLicenseApplications.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value).ApplicationID);
            frm.ShowDialog();
        }

        private void issueDrivingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDriverLicense frm = new frmIssueDriverLicense((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,_User);
            frm.ShowDialog();
            dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();

            
        }

        private void DeletetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int ApplicationID = clsLocalDrivingLicenseApplications.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value).ApplicationID;
            int LocalDrivingLicenseID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("Are You Sure do want to Delete this Application", " Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                clsTest.DeleteTest(LocalDrivingLicenseID);
                clsTestAppointment.DeleteTestAppointment(LocalDrivingLicenseID);
                clsLocalDrivingLicenseApplications.DeleteLocalDrivingLicenseByApplicationID(ApplicationID);
                clsApplicationBusinessLayer.DeleteApplication(ApplicationID);
                dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();
                {   //if (clsTest.DeleteTest(LocalDrivingLicenseID))
                    //{
                    //    if (clsTestAppointment.DeleteTestAppointment(LocalDrivingLicenseID))
                    //    {
                    //        if (clsLocalDrivingLicenseApplications.DeleteLocalDrivingLicenseByApplicationID(ApplicationID))
                    //        {
                    //            if (clsApplicationBusinessLayer.DeleteApplication(ApplicationID))
                    //            {

                    //                MessageBox.Show("Application Deleted Successfuly", "Delete");
                    //                dgvLocalDrivingLicenseApplications.DataSource = clsApplicationBusinessLayer.GetAllApplication();
                    //            }
                    //            else
                    //            {
                    //                MessageBox.Show("Application Deleted Field", "Delete Application");


                    //            }

                    //        }
                    //        else
                    //        {
                    //            MessageBox.Show("Application Deleted Field", "Delete Local Driving License");

                    //        }
                    //    }
                    //    else
                    //    {
                    //        MessageBox.Show("Application Deleted Field", "Delete TestAppointment");
                    //    }
                    //}
                    //else
                    //{
                    //    MessageBox.Show("Application Deleted Field", "Delete Test");

                    //}
                }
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

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            
            int PersonID = clsApplicationBusinessLayer.FinApplicationByID(clsLocalDrivingLicenseApplications.Find(LocalDrivingLicenseID).ApplicationID).ApplicantPersonID;

   
            frmLicenseHistory frm = new frmLicenseHistory(PersonID);
            frm.ShowDialog();
        }
    }
}
