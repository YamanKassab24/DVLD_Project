using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LIcenseBusinessLayer;
using LicenseClassesBussinessLayer;
using UserBusinessLayer;
using PersonBusinessLayer;
using ApplicationsBusinessLayer;
using ApplicationTypesBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using TestAppointmentsBussinessLayer;
using DetainLicenseBusinessLayer;

namespace DVLD__Project
{
    public partial class ctrDriverLicenseInfo : UserControl
    {
        int _ApplicationID=-1;
        clsLicense _License = new clsLicense();
        public ctrDriverLicenseInfo()
        {
            InitializeComponent();
        }
        public int ApplicationID
        {
            get
            {
                return _ApplicationID;
            }
            set
            {
                _ApplicationID = value;
                _License = clsLicense.FindLicensebyApplicationID(_ApplicationID);
                LoadData();
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }
        void LoadData()
        {
            
           if(_License==null)
            {
                return;
            }
                if (_License.LicenseId != -1)
                {
                    lbClassName.Text = clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).ClassName;

                }


         
             


            clsPerson _Person = clsPerson.FindPersonByID(clsApplicationBusinessLayer.FinApplicationByID(_ApplicationID).ApplicantPersonID);

            lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            lbLicenseID.Text = _License.LicenseId.ToString();
            lbNationalNo.Text = _Person.NationalNumber;
            if(_Person.Gendor==0)
            {
                lbGendor.Text = "Male";
            }
            else
            {
                lbGendor.Text = "Female";
            }
            lbIssueDate.Text = _License.IssueDate.ToShortDateString();


            switch(_License.IssueReason)
            {
                case 1:
                    lbIssueReason.Text = "FirstTime";
                    break;
                case 2:
                    lbIssueReason.Text = "Renew";
                    break;
                case 3:
                    lbIssueReason.Text = "Replacement For Lost";
                    break;
                case 4:
                    lbIssueReason.Text = "Replacement For Damage";
                    break;



            }
            
            lbNotes.Text = _License.Notes;
            if(_License.IsActive==true)
            {
                lbIsActive.Text = "Yes";
            }
            else
            {
                lbIsActive.Text = "No";

            }
            lbDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lbExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            lbDriverID.Text = _License.DriverID.ToString();
            
            if(clsDetainLicense.IsFoundLicenseDetained(_License.LicenseId))
            {

                lbIsDetained.Text = "Yes";
            }
            else
            {
                lbIsDetained.Text = "No";
            }

            if (!string.IsNullOrEmpty(_Person.ImagePath))
            {
                pbPhotoPerson.ImageLocation = _Person.ImagePath;
            }
            else
            {
                pbPhotoPerson.Visible = false;
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void ctrDriverLicenseInfo_Load(object sender, EventArgs e)
        {
           
        }
    }
}
