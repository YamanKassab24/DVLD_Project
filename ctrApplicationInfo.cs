using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ApplicationsBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using LicenseClassesBussinessLayer;
using ApplicationTypesBusinessLayer;
using PersonBusinessLayer;
using UserBusinessLayer;

namespace DVLD__Project
{
    public partial class ctrApplicationInfo : UserControl
    {
        int _LocalDrivingLicenseID=-1;
        int _ApplicationID = -1;
        clsLocalDrivingLicenseApplications _LocalDrivingLicense = new clsLocalDrivingLicenseApplications();
        clsApplicationBusinessLayer _Application = new clsApplicationBusinessLayer();
        clsPerson _Person = new clsPerson();
        public ctrApplicationInfo()
        {
            InitializeComponent();
        }

        public int LocalDrivingLicenseID
        {

            get
            {
                return _LocalDrivingLicenseID;
            }

            set
            {
                _LocalDrivingLicenseID = value;
            LoadData(_LocalDrivingLicenseID);


            }

        }
      void  LoadData(int LocalDrivingLicenseID)
        {
            if((LocalDrivingLicenseID != -1) && (LocalDrivingLicenseID !=null)&& (LocalDrivingLicenseID!=0) )
            {
                _ApplicationID = clsLocalDrivingLicenseApplications.Find(LocalDrivingLicenseID).ApplicationID;
                _Application = clsApplicationBusinessLayer.FinApplicationByID(_ApplicationID);
                _LocalDrivingLicense = clsLocalDrivingLicenseApplications.Find(LocalDrivingLicenseID);
            }
            else
            {
                return;
            }
            _Person = clsPerson.FindPersonByID(_Application.ApplicantPersonID);

            lbDrivingLicenseId.Text = _LocalDrivingLicense.LocalDrivingLicenseApplicationID.ToString();
            lbLicenseClassName.Text = clsLicenseClassesBusinessLayer.Find(_LocalDrivingLicense.LicenseClassesID).ClassName;
            lbPassedTests.Text = clsLocalDrivingLicenseApplications.GetPassedTest(_LocalDrivingLicense.LocalDrivingLicenseApplicationID).ToString() + "/" + "3";
            lbApplicationID.Text = _Application.ApplicationID.ToString();
            if(_Application.ApplicationStatus==1)
            {
                lbStatus.Text = "New";
            }
            if(_Application.ApplicationStatus==2)
            {
                lbStatus.Text = "Cancelled";
            }
            if (_Application.ApplicationStatus == 3)
            {
                lbStatus.Text = "Completed";
            }
            lbFees.Text = _Application.PaidFees.ToString();
            lbType.Text = clsApplicationTypes.FindApplicationTypeByID(_Application.ApplicationTypeID).ApplicationTypeTitle;
            lbApplicantFullName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            lbApplicationDate.Text = _Application.ApplicationDate.ToShortDateString();
            lbApplicationStatusDate.Text = _Application.LastStatusDate.ToShortDateString();
            lbCreatedByUser.Text = clsUser.FindUserByID(_Application.CreatedByUserID).UserName;
        }

        private void ctrApplicationInfo_Load(object sender, EventArgs e)
        {
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DetailsPerson frm = new DetailsPerson(_Person);
            frm.ShowDialog();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
