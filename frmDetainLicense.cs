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
using UserBusinessLayer;
using DetainLicenseBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using ApplicationTypesBusinessLayer;
using LicenseClassesBussinessLayer;

namespace DVLD__Project
{
    public partial class frmDetainLicense : Form
    {
        clsUser _User = new clsUser();
        int LocalLicenseID = 0;
        clsLicense _License = new clsLicense();
        int ApplicationDetainLicenseID = 0;
        public frmDetainLicense(clsUser User)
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
                if(clsDetainLicense.IsFoundLicenseDetained(LocalLicenseID))
                {
                    MessageBox.Show("Selected License i already detained ,chose another One. ","Not Allowed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    btnDetain.Enabled = false;
                }
                if (_License.IsActive == false)
                {
                    MessageBox.Show("Selected License is Not Active , chose Another ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnDetain.Enabled = false;
                }
                lbShowLicenseHistory.Enabled = true;
                lbLicenseID.Text = LocalLicenseID.ToString();

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            LoadData();
        }
       void LoadData()
        {

            lbDetainDate.Text = DateTime.Now.ToShortDateString();
            lbCreatedBy.Text = _User.UserName;

        }
        //int AddNewApplication()
        //{

        //    clsApplicationBusinessLayer Application = new clsApplicationBusinessLayer();
        //    Application.ApplicantPersonID = clsApplicationBusinessLayer.FinApplicationByID(_License.ApplicationID).ApplicantPersonID;
        //    Application.ApplicationDate = DateTime.Now;
           
        //        Application.ApplicationTypeID = 5;
              

              
        //        Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(5).ApplicationFees;


       
        //    Application.ApplicationStatus = 3;
        //    Application.LastStatusDate = DateTime.Now;

        //    Application.CreatedByUserID = _User.UserID;

        //    if (Application.Save())
        //    {
        //        return Application.ApplicationID;
        //    }
        //    else
        //    {
        //        return 0;
        //    }
        //}
        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You sure You want to Detain  This License ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
              
                clsDetainLicense DetainLicense = new clsDetainLicense();
                DetainLicense.LicenseID = LocalLicenseID;
                DetainLicense.DetainDate = DateTime.Now;
                DetainLicense.FineFees = numFees.Value;
                DetainLicense.CreatedbyUserID = _User.UserID;
                DetainLicense.IsReleased = false ;
                DetainLicense.ReleaseDate = null;
                DetainLicense.ReleasedByUserID = null;
                DetainLicense.ReleaseApplicationID = null;
               
        
                if (DetainLicense.Save())
                {
                    MessageBox.Show(" License Detained Successfully With ID : " + DetainLicense.DetainID, "License Detained");
                    lbDetainID.Text = DetainLicense.DetainID.ToString();
                    btnDetain.Enabled = false;
                    lbShowLicenseInfo.Enabled = true;
                    ctrFilterLicenseInfo1.DisEableGbFilter = false;
                }
                else
                {
                    MessageBox.Show(" License Detain  Field With ID : " +LocalLicenseID, "License Detain");

                }
            }
        }

        private void lbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsApplicationBusinessLayer.FinApplicationByID(clsLicense.FindLicenseByLicenseID(LocalLicenseID).ApplicationID).ApplicantPersonID);
            frm.ShowDialog();
        }

        private void lbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
                ShowLicenseInfo frm = new ShowLicenseInfo(clsLicense.FindLicenseByLicenseID( LocalLicenseID).ApplicationID);
                frm.ShowDialog();

            
        }
    }
}
