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
using DriverBusinessLayer;
using ApplicationsBusinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using LIcenseBusinessLayer;
using LicenseClassesBussinessLayer;

namespace DVLD__Project
{
    public partial class frmIssueDriverLicense : Form
    {
        int _LocalDrivingLicenseID = -1;
        //int _ApplicationID = -1;
        clsApplicationBusinessLayer _Application = new clsApplicationBusinessLayer();
        clsLocalDrivingLicenseApplications _LocalDrivingLicense = new clsLocalDrivingLicenseApplications();
        clsLicense _License = new clsLicense();
        clsUser _User = new clsUser();
        public frmIssueDriverLicense(int LocalDrivingLicenseID,clsUser User)
        {
            InitializeComponent();
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _User = User;
            _LocalDrivingLicense = clsLocalDrivingLicenseApplications.Find(_LocalDrivingLicenseID);
            _Application = clsApplicationBusinessLayer.FinApplicationByID(_LocalDrivingLicense.ApplicationID);
        }
        int AddDriver()
        {
            clsDriver Driver = new clsDriver();

            if ((Driver=clsDriver.FindDriverByPersonID( _Application.ApplicantPersonID))==null)
            {

                int DriverID = -1;
                Driver.PersonID = _Application.ApplicantPersonID;
                Driver.CreatedByUserID = _User.UserID;
                Driver.CreatedDate = DateTime.Now;
                if (Driver.save())
                {
                    DriverID = Driver.DriverID;
                }
                return DriverID;
            }
           else
            {
                return Driver.DriverID;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            _License.ApplicationID = _Application.ApplicationID;
            _License.DriverID = AddDriver();
            _License.LicenseClassID = _LocalDrivingLicense.LicenseClassesID;
            _License.IssueDate = DateTime.Now;
            _License.ExpirationDate = DateTime.Now.AddYears(clsLicenseClassesBusinessLayer.Find(_LocalDrivingLicense.LicenseClassesID).DefaultValidityLength)  ;
            _License.Notes = txtNotes.Text;
            _License.PaidFees = clsLicenseClassesBusinessLayer.Find(_LocalDrivingLicense.LicenseClassesID).ClassFees;
            _License.IsActive = true;
            _License.IssueReason =1;
            _License.createdByUserID = _User.UserID;
            if (_License.Save())
            {

                if (MessageBox.Show("License Issue Successfully With License ID = " + _License.LicenseId, "Succeeded", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
                {
                    if(clsApplicationBusinessLayer.UpdateStatusApplication(_License.ApplicationID,3))
                    {
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Cannot Update Status");
                    }
                }
            }
            else
            {

                MessageBox.Show("Feild Save");
            
            }









        }

        private void frmIssueDriverLicense_Load(object sender, EventArgs e)
        {
            ctrApplicationInfo1.LocalDrivingLicenseID = _LocalDrivingLicenseID;
        }
    }
}
