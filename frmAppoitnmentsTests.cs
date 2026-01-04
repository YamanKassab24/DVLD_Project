using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestAppointmentsBussinessLayer;
using UserBusinessLayer;
using TestBussinessLayer;

namespace DVLD__Project
{
    public partial class frmAppoitnmentsTests : Form
    {
        int _LocalDrivingLicenseID = -1;
        int _TestTypeID = -1;
        clsUser _User = new clsUser();
        public frmAppoitnmentsTests(int LocalDrivingLicenseID,clsUser user,int TestTypeID=1)
        {
            InitializeComponent();
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _TestTypeID = TestTypeID;
            ctrApplicationInfo1.LocalDrivingLicenseID = _LocalDrivingLicenseID;
            _User = user;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAppoitnmentsTests_Load(object sender, EventArgs e)
        {
            if(_TestTypeID==1)
            {
                lbTestName.Text = " Vision Test Appointments ";
                pbTestPhoto.Image = Properties.Resources.Vision_512;
            }
            if (_TestTypeID == 2)
            {
                lbTestName.Text = " Written Test Appointments ";
                pbTestPhoto.Image = Properties.Resources.Written_Test_512;
            }
            if (_TestTypeID == 3)
            {
                lbTestName.Text = " Street Test Appointments ";
                pbTestPhoto.Image = Properties.Resources.driving_test_512;
            }
            dgvAppointmentDate.DataSource = clsTestAppointment.GetSelectAppointment(_LocalDrivingLicenseID,_TestTypeID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (clsTestAppointment.ReturnTestResultDesc (_LocalDrivingLicenseID, _TestTypeID))
            {
                    MessageBox.Show("Person Already passed this Test before,You can only retake a Field test. ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (clsTestAppointment.ActiveAppoitment(_TestTypeID, _LocalDrivingLicenseID))
                {
                    MessageBox.Show("Person Already have an Active Appointment for this Test,You cannot add new Appointment. ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    frmSechduleTests frm = new frmSechduleTests(_LocalDrivingLicenseID, _TestTypeID, _User);
                    frm.ShowDialog();
                    dgvAppointmentDate.DataSource = clsTestAppointment.GetSelectAppointment(_LocalDrivingLicenseID, _TestTypeID);
                }

            
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvAppointmentDate.CurrentRow.Cells[0].Value;
            frmSechduleTests frm = new frmSechduleTests(_LocalDrivingLicenseID, _TestTypeID ,_User, AppointmentID);
            frm.ShowDialog();
            dgvAppointmentDate.DataSource = clsTestAppointment.GetSelectAppointment(_LocalDrivingLicenseID, _TestTypeID);
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest frm = new frmTakeTest((int)dgvAppointmentDate.CurrentRow.Cells[0].Value,_User);
            frm.ShowDialog();
            dgvAppointmentDate.DataSource = clsTestAppointment.GetSelectAppointment(_LocalDrivingLicenseID, _TestTypeID);

        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitTestInfo = dgvAppointmentDate.HitTest(e.X, e.Y);
                if (hitTestInfo.RowIndex >= 0)
                {
                    dgvAppointmentDate.ClearSelection();
                    dgvAppointmentDate.Rows[hitTestInfo.RowIndex].Selected = true;
                }
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvAppointmentDate.SelectedRows.Count > 0)
            {
                var selectedRow = dgvAppointmentDate.SelectedRows[0];
                int cellValue = (int)selectedRow.Cells["AppointmentID"].Value;


               if(clsTestAppointment.IsLockedAppointment(cellValue))
                {
                    takeTestToolStripMenuItem.Enabled = false;
                }
               else
                {
                    takeTestToolStripMenuItem.Enabled = true;

                }

            }
            else
            {

                e.Cancel = true;
            }
        }
    }
}
