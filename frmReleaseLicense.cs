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
using ApplicationTypesBusinessLayer;
using LicenseClassesBussinessLayer;
using LIcenseBusinessLayer;
using UserBusinessLayer;
using DetainLicenseBusinessLayer;

namespace DVLD__Project
{
    public partial class frmReleaseLicense : Form
    {
        public int LicenseID
        {

            set
            {
                LocalLicenseID = value;
                ctrFilterLicenseInfo1.DisEableGbFilter=true;

                ctrFilterLicenseInfo1.LicenseIDWithReleaseMode = LocalLicenseID;
                ctrInternationalLicense_InternationalLicenseIDChanged(this, value);

            }
            get
            {
                return LocalLicenseID;
            }
        
        }
        int LocalLicenseID = 0;
        clsUser _User = new clsUser();
        clsLicense _License = new clsLicense();
        clsDetainLicense DetainLicense = new clsDetainLicense();
        public frmReleaseLicense(clsUser User)
        {
            InitializeComponent();
            ctrFilterLicenseInfo1.LocalLicenseIDChanged += ctrInternationalLicense_InternationalLicenseIDChanged;
            _User = User;
        }
        private void ctrInternationalLicense_InternationalLicenseIDChanged(object sender, int newValue)
        {
            LocalLicenseID = newValue;
            _License = clsLicense.FindLicenseByLicenseID(LocalLicenseID);


            if (clsLicense.IsFoundLicense(LocalLicenseID))
            {
                lbLicenseID.Text = LocalLicenseID.ToString();
                if (clsDetainLicense.IsFoundLicenseDetained(LocalLicenseID))
                {
                    
                    DetainLicense = clsDetainLicense.FindByLicenseID(LocalLicenseID);
                    lbDetainID.Text = DetainLicense.DetainID.ToString();
                    lbDetainDate.Text = DetainLicense.DetainID.ToString();
                    lbDetainDate.Text = DetainLicense.DetainDate.ToShortDateString();
                    lbApplicatoinFees.Text = clsApplicationTypes.FindApplicationTypeByID(5).ApplicationFees.ToString();
                    lbCreatedBy.Text = clsUser.FindUserByID(DetainLicense.CreatedbyUserID).UserName;
                    lbFineFees.Text = DetainLicense.FineFees.ToString();
                    lbTotalFees.Text = (clsApplicationTypes.FindApplicationTypeByID(5).ApplicationFees + DetainLicense.FineFees).ToString();

                }
              else  
                {
                    MessageBox.Show("Selected License is Not detained ,chose another One. ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRelease.Enabled = false;
                }
                if (_License.IsActive == false)
                {
                    MessageBox.Show("Selected License is Not Active , chose Another ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRelease.Enabled = false;
                }
                lbShowLicenseHistory.Enabled = true;
               

            }


        }
        private void frmReleaseLicense_Load(object sender, EventArgs e)
        {

        }
        int AddNewApplication()
        {

            clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
            Application.ApplicantPersonID = clsApplicationBusinessLayer.FinApplicationByID(_License.ApplicationID).ApplicantPersonID;
            Application.ApplicationDate = DateTime.Now;

            Application.ApplicationTypeID = 5;



            Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(5).ApplicationFees;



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
        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You sure You want to rekease this detained License ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
               
                DetainLicense.ReleaseDate = DateTime.Now;
                DetainLicense.ReleasedByUserID = _User.UserID;
                DetainLicense.ReleaseApplicationID = AddNewApplication();


                if (DetainLicense.Save())
                {
                    MessageBox.Show(" Detained License released Successfully ", "Detained License Released ");
                    lbApplicationReleaseID.Text = DetainLicense.ReleaseApplicationID.ToString();
                    btnRelease.Enabled = false;
                    lbShowLicenseInfo.Enabled = true;
                    ctrFilterLicenseInfo1.DisEableGbFilter = false;
                }
                else
                {
                    MessageBox.Show(" License Detain  Field With ID : " + LocalLicenseID, "License Detain");

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseInfo frm = new ShowLicenseInfo(clsLicense.FindLicenseByLicenseID(LocalLicenseID).ApplicationID);
            frm.ShowDialog();
        }

        private void lbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID(LocalLicenseID).ApplicationID).ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
