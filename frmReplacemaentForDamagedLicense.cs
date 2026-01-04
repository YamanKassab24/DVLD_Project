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
using LicenseClassesBussinessLayer;
using LIcenseBusinessLayer;
using ApplicationTypesBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;

namespace DVLD__Project
{
    public partial class frmReplacemaentForDamagedLicense : Form
    {
        clsUser _User = new clsUser();
        int LocalLicenseID = 0;
        int ReplacementApplicationID = 0;
        clsLicense _License = new clsLicense();
        public frmReplacemaentForDamagedLicense(clsUser User)
        {
            InitializeComponent();
            ctrInternationalLicenseInfo1.LocalLicenseIDChanged += ctrInternationalLicense_InternationalLicenseIDChanged;

            _User = User;
            
        }

        private void frmReplacemaentForDamagedLicense_Load(object sender, EventArgs e)
        {
            rbDamaged.Checked = true;

            LoadDate();



        }
        int AddNewApplication()
        {

            clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
            Application.ApplicantPersonID = clsApplicationBusinessLayer.FinApplicationByID(_License.ApplicationID).ApplicantPersonID;
            Application.ApplicationDate = DateTime.Now;
            if(rbDamaged.Checked==true)
            {
                Application.ApplicationTypeID = 4;
                Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(4).ApplicationFees;

            }
            else
            {
                Application.ApplicationTypeID = 3;
                Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(3).ApplicationFees;


            }
            Application.ApplicationStatus = 3;
            Application.LastStatusDate = DateTime.Now;
        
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
        private void ctrInternationalLicense_InternationalLicenseIDChanged(object sender, int newValue)
        {
            LocalLicenseID = newValue;
            _License = clsLicense.FindLicenseByLicenseID(LocalLicenseID);


            if (clsLicense.IsFoundLicense(LocalLicenseID))
            {
                btnIssue.Enabled = true;
                lbOldLicenseID.Text = LocalLicenseID.ToString();
                lbShowLicenseHistory.Enabled = true;
               
                if (_License.IsActive == false)
                {
                    MessageBox.Show("Selected License is Not Active , chose Another ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnIssue.Enabled = false;
                }

            }


        }
        void LoadDate()
        {
            lbCreatedBy.Text = _User.UserName.ToString();
            if(rbLost.Checked==true)
            {
                lbApplicationFees.Text = clsApplicationTypes.FindApplicationTypeByID(3).ApplicationFees.ToString();

            }
            else
            {
                lbApplicationFees.Text = clsApplicationTypes.FindApplicationTypeByID(4).ApplicationFees.ToString();

            }
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();





        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You sure You want to Replacement  This License ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                ReplacementApplicationID = AddNewApplication();
                clsLicense ReplacementLicense = new clsLicense();
                ReplacementLicense.ApplicationID = ReplacementApplicationID;
                ReplacementLicense.DriverID = _License.DriverID;
                ReplacementLicense.LicenseClassID = _License.LicenseClassID;
                ReplacementLicense.IssueDate = DateTime.Now;
                ReplacementLicense.Notes = _License.Notes;
                ReplacementLicense.ExpirationDate = _License.ExpirationDate;
                ReplacementLicense.PaidFees = clsLicenseClassesBusinessLayer.Find(_License.LicenseClassID).ClassFees;
                ReplacementLicense.IsActive = true;
                if(rbDamaged.Checked==true)
                {
                    ReplacementLicense.IssueReason = 4;
                }
                else
                {
                    ReplacementLicense.IssueReason = 3;

                }
                ReplacementLicense.createdByUserID = _User.UserID;
                if (ReplacementLicense.Save())
                {
                    MessageBox.Show(" License Replaced Successfuly With ID : " + ReplacementLicense.LicenseId, "License Replacement");
                    clsLocalDrivingLicenseApplications.UpdateApplicationID(_License.ApplicationID, ReplacementLicense.ApplicationID);

                    lbReplacementApplicationId.Text = ReplacementLicense.ApplicationID.ToString();
                    lbReplacementLicenseID.Text = ReplacementLicense.LicenseId.ToString();
                    clsLicense.DisActiveLicense(LocalLicenseID);
                   
                    lbShowNewLicenseInfo.Enabled = true;
                    btnIssue.Enabled = false;
                    ctrInternationalLicenseInfo1.DisEableGbFilter = false;
                }
                else
                {
                    MessageBox.Show(" License Replaced Field With ID ", "License Replacement");

                }
            }
        }

        private void lbShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ReplacementApplicationID != 0)
            {
                ShowLicenseInfo frm = new ShowLicenseInfo(ReplacementApplicationID);
                frm.ShowDialog();

            }
        }

        private void lbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID(LocalLicenseID).ApplicationID).ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
