using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ApplicationsBusinessLayer;
using LIcenseBusinessLayer;
using ApplicationTypesBusinessLayer;
using UserBusinessLayer;
using InternationalLicenseApplicationBusinessLayer;

namespace DVLD__Project
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        clsUser _User = new clsUser();
        int _InternationalLicenseID = 0;
        int LocalLicenseID = 0;
        public int InternationalLicenseID
            {
            set
            {
                _InternationalLicenseID = value;
            }
            get
            {
                return _InternationalLicenseID;
            }
           }
        public frmNewInternationalLicenseApplication(clsUser User)
        {
            InitializeComponent();
            ctrInternationalLicenseInfo1.InternationalLicenseIDChanged += ctrInternationalLicense_InternationalLicenseIDChanged;
            ctrInternationalLicenseInfo1.LocalLicenseIDChanged += ctrInternationalLicense_LocalLicenseIDChanged;
            _User = User;
        }
        private void ctrInternationalLicense_LocalLicenseIDChanged(object sender, int newValue)
        {
            LocalLicenseID = newValue;
            if(clsLicense.IsFoundLicense(LocalLicenseID))
            {
                lbShowLicenseHistory.Enabled = true;

                if (!clsLicense.IsFoundLicenseWithDriverIDAndLicenseClassID(clsLicense.FindLicenseByLicenseID(LocalLicenseID).DriverID, 3))
                {
                    MessageBox.Show("Person did not have Local License from LicenseCLass Ordinary driving License", "Not Allowed ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if ((InternationalLicenseID = clsInternationalApplications.IsFoundInternationalID(LocalLicenseID)) > 0)
                {
                    MessageBox.Show("Person Already have Internatioal License With ID : " + InternationalLicenseID, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnIssue.Enabled = false;
                    lbShowLicenseInfo.Enabled = true;
                   

                    return;
                }
            }
            

        }
        private void ctrInternationalLicense_InternationalLicenseIDChanged(object sender, int newValue)
        {
            InternationalLicenseID = newValue;
          
        }
        public void EnableIssueButton(bool Value)
        {
            btnIssue.Enabled = Value;
        }
        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrInternationalLicenseInfo1.CurrentForm = this;
            LoadData();
            
        }
        void LoadData()
        {
           
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbIssueDate.Text = DateTime.Now.ToShortDateString();
            lbExpirationDate.Text = DateTime.Now.ToShortDateString();
            lbFees.Text = clsApplicationTypes.FindApplicationTypeByID(6).ApplicationFees.ToString();
            lbCreatedBy.Text = _User.UserName;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        int AddNewApplication()
        {

            clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
            Application.ApplicantPersonID = clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID(ctrInternationalLicenseInfo1.LocalLicenseID).ApplicationID).ApplicantPersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = 6;
            Application.ApplicationStatus = 3;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(6).ApplicationFees;
            Application.CreatedByUserID = _User.UserID;

            if(Application.Save())
            {
                return Application.ApplicationID;
            }
            else
            {
                return 0;
            }
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
           

            
            int InternationalApplicationID= AddNewApplication();
            clsInternationalApplications InternationalLicense = new clsInternationalApplications();
            InternationalLicense.ApplicationID = InternationalApplicationID;
            InternationalLicense.DriverID = clsLicense.FindLicenseByLicenseID(LocalLicenseID).DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = LocalLicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;
            InternationalLicense.CreatedByUserID = _User.UserID;
            if(InternationalLicense.Save())
            {
                MessageBox.Show("International License Issued With ID : "+InternationalLicense.internationalLicenseID,"License Issued");
                lbInternationalLicenseID.Text = InternationalLicense.internationalLicenseID.ToString();
                lbInternationalApplicationId.Text = InternationalApplicationID.ToString();
                InternationalLicenseID = InternationalLicense.internationalLicenseID;
                lbShowLicenseInfo.Enabled = true;
                btnIssue.Enabled = false;
                ctrInternationalLicenseInfo1.DisEableGbFilter = false;

            }
            else
            {
                MessageBox.Show("International License Save Field " + InternationalLicense.internationalLicenseID, "Error");

            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID(LocalLicenseID).ApplicationID).ApplicantPersonID);
            frm.ShowDialog();


        }

        private void ctrInternationalLicenseInfo1_Load(object sender, EventArgs e)
        {

        }

        private void lbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(InternationalLicenseID!=0)
            {
                frmInternationaDriverInfo frm = new frmInternationaDriverInfo(InternationalLicenseID);
                frm.ShowDialog();
            }
            
        }
    }
}
