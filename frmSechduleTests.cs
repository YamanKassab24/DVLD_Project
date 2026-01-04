using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LocalDrivingLicenseApplicationsBusinessLayer;
using ApplicationsBusinessLayer;
using TestTypesBusinessLayer;
using LicenseClassesBussinessLayer;
using PersonBusinessLayer;
using TestAppointmentsBussinessLayer;
using UserBusinessLayer;
using ApplicationTypesBusinessLayer;

namespace DVLD__Project
{
    public partial class frmSechduleTests : Form
    {
        int _LocalDrivingLicenseID;
            int _TestTypeID;
        int _AppointmentID;
        private enum eMode { AddNew = 0, Update = 1 };
        private eMode Mode = eMode.AddNew;
        clsLocalDrivingLicenseApplications _LocalDrivingLicense = new clsLocalDrivingLicenseApplications();
        clsApplicationBusinessLayer _Application = new clsApplicationBusinessLayer();
        clsLicenseClassesBusinessLayer _LicenseClass = new clsLicenseClassesBusinessLayer();
        clsPerson _Person = new clsPerson();
        clsUser _User = new clsUser();
        clsTestAppointment _Appointment = new clsTestAppointment();
        
        public frmSechduleTests(int LocalDrivingLicenseID,int TestTypeID,clsUser User, int AppointmentID = -1)
        {
            InitializeComponent();
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _AppointmentID = AppointmentID;
            _TestTypeID = TestTypeID;
            if (_AppointmentID == -1)
            {

                Mode = eMode.AddNew;
                

            }
            else
            {
                Mode = eMode.Update;

            }
            _User = User;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        void LoadData()
        {



           
                if ((_LocalDrivingLicenseID != null) && (_LocalDrivingLicenseID != 0) && (_TestTypeID != null) && (_TestTypeID != 0))
                {
                    _LocalDrivingLicense = clsLocalDrivingLicenseApplications.Find(_LocalDrivingLicenseID);
                    _Application = clsApplicationBusinessLayer.FinApplicationByID(_LocalDrivingLicense.ApplicationID);
                    _LicenseClass = clsLicenseClassesBusinessLayer.Find(_LocalDrivingLicense.LicenseClassesID);
                    _Person = clsPerson.FindPersonByID(_Application.ApplicantPersonID);
                }
                else
                {
                    return;
                }

            int Trial = clsTestAppointment.GetCountTrial(_LocalDrivingLicenseID, _TestTypeID);
            lbDLAppID.Text = _LocalDrivingLicense.LocalDrivingLicenseApplicationID.ToString();
            lbClassName.Text = _LicenseClass.ClassName;
            lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            if (Trial < 0)
            {
                lbTrial.Text = "0";
            }
            else
            {
                lbTrial.Text = Trial.ToString();
            }
            lbFees.Text = clsTestType.FindTestTypeByID(_TestTypeID).TestFees.ToString();
             if(clsTestAppointment.IsFoundAppointment(_TestTypeID,_LocalDrivingLicenseID))
              {
                decimal RetakeTestFees = clsApplicationTypes.FindApplicationTypeByID(7).ApplicationFees;
                gbReTest.Enabled = true;
                lbRetakeTestTotalFees.Text = (clsTestType.FindTestTypeByID(_TestTypeID).TestFees + RetakeTestFees).ToString();
                lbRetakeTestFees.Text = RetakeTestFees.ToString();

               }

            if(Mode==eMode.Update)
            {
                _Appointment = clsTestAppointment.Find(_AppointmentID);
                if (_Appointment == null)
                {
                    MessageBox.Show("This form will be closed because No Appointment with ID = " + _AppointmentID);
                    this.Close();
                    return;
                }
                dateTimePicker1.Value = _Appointment.AppointmentDate;
                if (_Appointment.RetakeTestApplicationID != null)
                {
                    lbRetakeTestID.Text = _Appointment.RetakeTestApplicationID.ToString();
                }
                   
                if (clsTestAppointment.IsLockedAppointment(_AppointmentID))
                {
                    dateTimePicker1.Enabled = false;
                    btnSave.Enabled = false;
                    lbLockedAppointment.Visible = true;
                }
               
            }
            


        }
        private void frmSechduleTests_Load(object sender, EventArgs e)
        {
            if (_TestTypeID == 1)
            {
               
                pbTestPhoto.Image = Properties.Resources.Vision_512;
            }
            if (_TestTypeID == 2)
            {
              
                pbTestPhoto.Image = Properties.Resources.Written_Test_512;
            }
            if (_TestTypeID == 3)
            {
              
                pbTestPhoto.Image = Properties.Resources.driving_test_512;
            }
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        int GetApplicationIDRetakeTest()
        {
            int ApplicationID = -1;
            clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
            Application.ApplicantPersonID = _Person.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = 7;
            Application.ApplicationStatus = 3;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(7).ApplicationFees;
            Application.CreatedByUserID = _User.UserID;
            if(Application.Save())
            {
                ApplicationID = Application.ApplicationID;
            }


            return ApplicationID;
        }
           
        private void btnSave_Click(object sender, EventArgs e)
        {
            _Appointment.TestTypeID = _TestTypeID;
            _Appointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseID;
            _Appointment.AppointmentDate = dateTimePicker1.Value;
            _Appointment.CreatedByUserID = _User.UserID;
            _Appointment.Paidfees = clsTestType.FindTestTypeByID(_TestTypeID).TestFees;
            _Appointment.IsLocked = false;
            if (clsTestAppointment.IsFoundAppointment(_TestTypeID, _LocalDrivingLicenseID))
            {

                _Appointment.RetakeTestApplicationID = GetApplicationIDRetakeTest();
            }
            else
            {
                _Appointment.RetakeTestApplicationID = null;
            }



            if (_Appointment.Save())
            {
                MessageBox.Show("Data Saved Successfuly");

                Mode = eMode.Update;
                if(_Appointment.RetakeTestApplicationID!=null)
                lbRetakeTestID.Text = _Appointment.RetakeTestApplicationID.ToString();

            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.");
            }
        }
    }
}
