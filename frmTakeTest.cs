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
using ApplicationsBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using UserBusinessLayer;
using PersonBusinessLayer;
using LicenseClassesBussinessLayer;
using TestBussinessLayer;
namespace DVLD__Project
{
    
    public partial class frmTakeTest : Form
    {
        
        int _TestAppointmentID = -1;
        clsTest _Test = new clsTest();
        clsTestAppointment _TestAppointment = new clsTestAppointment();
        clsLocalDrivingLicenseApplications _LocalDrivingLicense = new clsLocalDrivingLicenseApplications();
        clsApplicationBusinessLayer _Application = new clsApplicationBusinessLayer();
        clsUser _User = new clsUser();
        clsPerson _Person = new clsPerson();
        
        public frmTakeTest(int TestAppointmentID,clsUser User)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
            if(_TestAppointmentID!=-1)
            {
                _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);
                _LocalDrivingLicense = clsLocalDrivingLicenseApplications.Find(_TestAppointment.LocalDrivingLicenseApplicationID);
                _Application = clsApplicationBusinessLayer.FinApplicationByID(_LocalDrivingLicense.ApplicationID);
                _Person = clsPerson.FindPersonByID(_Application.ApplicantPersonID);
                _User = User;
            }
        }
        void LoadData()
        {
            int Trial = clsTestAppointment.GetCountTrial(_LocalDrivingLicense.LocalDrivingLicenseApplicationID, _TestAppointment.TestTypeID);
            lbDLAppID.Text = _LocalDrivingLicense.LocalDrivingLicenseApplicationID.ToString();
            lbClassName.Text =clsLicenseClassesBusinessLayer.Find(_LocalDrivingLicense.LicenseClassesID).ClassName ;
            lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            if (Trial < 0)
            {
                lbTrial.Text = "0";
            }
            else
            {
                lbTrial.Text = Trial.ToString();
            }
            lbDate.Text = _TestAppointment.AppointmentDate.ToShortDateString();
            lbFees.Text = _TestAppointment.Paidfees.ToString();
            rbPass.Checked = true;
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void rbFail_CheckedChanged(object sender, EventArgs e)
        {

        }


        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Test.TestAppointmentID = _TestAppointmentID;
            _Test.Notes = txtNotes.Text;
            _Test.CreatedByUserID = _User.UserID;
            if(rbFail.Checked==true)
            {
                _Test.TestResult = false;
            }
            else
            {
                _Test.TestResult = true;
            }

            if(_Test.Save())
            {
                if(clsTestAppointment.UpdateAppointmentToLocked(_TestAppointmentID))
                MessageBox.Show("Data Saved Successfuly", "Take Test");
            }
            else
            {
                MessageBox.Show("Data Saved Field", "Take Test");

            }
        }
    }
}
