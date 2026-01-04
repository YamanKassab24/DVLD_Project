using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PersonBusinessLayer;
using UserBusinessLayer;
using ApplicationsBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using LicenseClassesBussinessLayer;
using LIcenseBusinessLayer;
using InternationalLicenseApplicationBusinessLayer;

namespace DVLD__Project
{
    public partial class ctrInternationalLicense : UserControl
    {
        int _LicenseID = 0;
        public ctrInternationalLicense()
        {
            InitializeComponent();
        }
        public int InternationalLicenseID
        {
            set
            {
                _LicenseID = value;
                LoadData();

            }
            get
            {
                return _LicenseID;
            }


        }
        private void ctrInternationalLicense_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        void LoadData()
        {
            if(_LicenseID!=0 && _LicenseID != null)
            {
                clsPerson Person = new clsPerson();
                clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
                clsInternationalApplications InternationalLicense = new clsInternationalApplications();
                InternationalLicense = clsInternationalApplications.Find(_LicenseID);
                if(InternationalLicense!=null)
                {
                    Application = clsApplicationBusinessLayer.FinApplicationByID(InternationalLicense.ApplicationID);
                }
                if(Application!=null)
                {
                    Person = clsPerson.FindPersonByID(Application.ApplicantPersonID);
                }
                if(Person==null)
                {
                    return;
                }
                lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.ThirdName + " " + Person.LastName;
                lbInternationalLicenesID.Text = InternationalLicense.internationalLicenseID.ToString();
                lbInternationalApplicationID.Text = InternationalLicense.ApplicationID.ToString();
                lbLicenseID.Text = InternationalLicense.IssuedUsingLocalLicenseID.ToString();
                lbNationalNo.Text = Person.NationalNumber;
                if(Person.Gendor==1)
                {
                    lbGendor.Text = "Female";
                }
                else
                {
                    lbGendor.Text = "Male";
                }
                lbIssueDate.Text = InternationalLicense.IssueDate.ToShortDateString();
                if(InternationalLicense.IsActive==true)
                {
                    lbIsActive.Text = "Yes";
                }
                else
                {
                    lbIsActive.Text = "No";
                }
                lbDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
                lbDriverID.Text = InternationalLicense.DriverID.ToString();
                lbExpirationDate.Text = InternationalLicense.ExpirationDate.ToShortDateString();

                if (!string.IsNullOrEmpty(Person.ImagePath))
                {
                    PbPersonPhoto.ImageLocation = Person.ImagePath;
                }
                else
                {
                    PbPersonPhoto.Visible = false;
                }






            }
            else
            {
                return;
            }


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void PbPersonPhoto_Click(object sender, EventArgs e)
        {

        }
    }
}
