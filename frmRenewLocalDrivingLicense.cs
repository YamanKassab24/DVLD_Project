using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LicenseClassesBussinessLayer;
using LIcenseBusinessLayer;
using UserBusinessLayer;
using ApplicationsBusinessLayer;
using ApplicationTypesBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;


namespace DVLD__Project
{
    public partial class frmRenewLocalDrivingLicense : Form
    {
        clsUser _User = new clsUser();
        int LocalLicenseID = 0;
        clsLicense _License = new clsLicense();
        int RenewLicenseID = 0;
        int RenwewApplicationID = 0;
        public frmRenewLocalDrivingLicense(clsUser User)
        {
            InitializeComponent();
            ctrInternationalLicenseInfo1.LocalLicenseIDChanged += ctrInternationalLicense_InternationalLicenseIDChanged;

            _User = User;

        }
        private void ctrInternationalLicense_InternationalLicenseIDChanged(object sender, int newValue)
        {
            LocalLicenseID = newValue;
            _License = clsLicense.FindLicenseByLicenseID(LocalLicenseID);
            
           
                if(clsLicense.IsFoundLicense(LocalLicenseID))
              {
                lbExpirationDate.Text = DateTime.Now.AddYears(clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).DefaultValidityLength).ToShortDateString();
                lbLicenseFees.Text = clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).ClassFees.ToString();
                lbTotalFees.Text = (clsApplicationTypes.FindApplicationTypeByID(2).ApplicationFees + clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).ClassFees).ToString();
                lbOldLicenseID.Text = LocalLicenseID.ToString();
                lbShowLicenseHistory.Enabled = true;
                if (DateTime.Now < _License.ExpirationDate)
                {
                    MessageBox.Show("Selected License is Not yet expiared , it will expire On " + _License.ExpirationDate.ToShortDateString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRenew.Enabled = false;

                }
                if(_License.IsActive==false)
                {
                    MessageBox.Show("Selected License is Not Active , chose Another "  , "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRenew.Enabled = false;
                }


            }
           

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         void LoadData()
        {
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbIssueDate.Text = DateTime.Now.ToShortDateString();
            
               
                lbCreatedBy.Text = _User.UserName;
                lbApplicationFees.Text = clsApplicationTypes.FindApplicationTypeByID(2).ApplicationFees.ToString();

        }
        private void frmRenewLocalDrivingLicense_Load(object sender, EventArgs e)
        {
           
            LoadData();
        }

        private void ctrInternationalLicenseInfo1_Load(object sender, EventArgs e)
        {

        }

        private void lbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID(LocalLicenseID).ApplicationID).ApplicantPersonID);
            frm.ShowDialog();

        }
        int AddNewApplication()
        {

            clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
            Application.ApplicantPersonID = clsApplicationBusinessLayer.FinApplicationByID(_License.ApplicationID).ApplicantPersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = 2;
            Application.ApplicationStatus = 3;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(2).ApplicationFees;
            Application.CreatedByUserID = _User.UserID;

            if (Application.Save())
            {
                return Application.ApplicationID;
            }
            else
            {
                return 0;
            }
        }

            private void btnRenew_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("Are You sure You want to Renew This License ","Confirm",MessageBoxButtons.OKCancel,MessageBoxIcon.Question)==DialogResult.OK)
                {
                RenwewApplicationID = AddNewApplication();
                clsLicense RenewLicense = new clsLicense();
                RenewLicense.ApplicationID = RenwewApplicationID;
                RenewLicense.DriverID = _License.DriverID;
                RenewLicense.LicenseClassID = _License.LicenseClassID;
                RenewLicense.IssueDate = DateTime.Now;
                RenewLicense.ExpirationDate = DateTime.Now.AddYears(clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).DefaultValidityLength);
                RenewLicense.Notes = txtNotes.Text;
                RenewLicense.PaidFees = clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).ClassFees;
                RenewLicense.IsActive = true;
                RenewLicense.IssueReason = 2;
                RenewLicense.createdByUserID = _User.UserID;
                if (RenewLicense.Save())
                {
                    MessageBox.Show(" License Renew Successfuly With ID : " + RenewLicense.LicenseId, "License Renew");
                    clsLocalDrivingLicenseApplications.UpdateApplicationID(_License.ApplicationID,RenewLicense.ApplicationID);
                    lbRenewApplicationId.Text = RenewLicense.ApplicationID.ToString();
                    lbRenewLicenseID.Text = RenewLicense.LicenseId.ToString();
                    clsLicense.DisActiveLicense(LocalLicenseID);
                    RenewLicenseID = RenewLicense.LicenseId;
                    lbShowNewLicenseInfo.Enabled = true;
                    btnRenew.Enabled = false;
                    ctrInternationalLicenseInfo1.DisEableGbFilter = false;
                }
            }
        }

        private void lbShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(RenwewApplicationID != 0)
            {
                ShowLicenseInfo frm = new ShowLicenseInfo(RenwewApplicationID);
                frm.ShowDialog();

            }
           
        }
    }
}
