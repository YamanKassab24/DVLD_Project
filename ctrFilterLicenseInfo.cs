using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using LicenseClassesBussinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using LIcenseBusinessLayer;
using InternationalLicenseApplicationBusinessLayer;
using ApplicationsBusinessLayer;
using ApplicationTypesBusinessLayer;
using UserBusinessLayer;

namespace DVLD__Project
{
    public partial class ctrFilterLicenseInfo : UserControl
    {
        clsUser _User = new clsUser();
        int _LocalLicenseID = 0;
        int _InternationalLicenseID = 0;
        int _InternationalApplicationID = 0;
        bool _DisableGbFilter = true;

       public int LicenseIDWithReleaseMode
        {
         set
            {
                txtFilter.Text = value.ToString();
                button1.PerformClick();
                gbFilter.Enabled = false;
                ctrDriverLicenseInfo1.ApplicationID = clsLicense.FindLicenseByLicenseID(value).ApplicationID;

            }
            get
            {
                return _LocalLicenseID;
            }

        }
        public ctrFilterLicenseInfo()
        {
            InitializeComponent();
         
        }
        public Form CurrentForm { get; set; }
        public clsUser User {
            set {
                _User = value;
            }
            get
            {
                return _User;
            }

        }

        public int LocalLicenseID
        {
            set
            {
                _LocalLicenseID = value;
            }
            get
            {
                return _LocalLicenseID;
            }


        }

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

        public int InternationalApplicationID
        {
            set
            {
                _InternationalApplicationID = value;

            }
            get
            {
                return _InternationalApplicationID;
            }

        }

        public event EventHandler<int> InternationalLicenseIDChanged;
        public event EventHandler<int> LocalLicenseIDChanged;

        public bool  DisEableGbFilter
            {
            set
            {
                _DisableGbFilter = value;
                gbFilter.Enabled = _DisableGbFilter;
               
            }
        get
        {
                return _DisableGbFilter;

           }



            }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        public void EnableIssueButton(bool value)
        {
            if (CurrentForm != null)
            {
                Button btnIssue = (Button)CurrentForm.Controls["btnIssue"];
                btnIssue.Enabled = value;
            }
        }

        
        public void UpdateLocalLicenseID(int LocalLicenseID)
        {
            if (CurrentForm != null)
            {
                GroupBox gbApplicationInfo = (GroupBox)CurrentForm.Controls["gbApplicationInfo"];
                foreach (Control control in gbApplicationInfo.Controls)
                {
                    if (control is Label label)
                    {
                        if (label.Name == "lbLocalLicenseID")
                        {
                            label.Text = LocalLicenseID.ToString();
                        }
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Click += new EventHandler(button1_Click);
            int InterLicenseID = 0;
           
            clsLicense License = new clsLicense();
            if (!string.IsNullOrEmpty(txtFilter.Text))
            {
                _LocalLicenseID = Convert.ToInt32(txtFilter.Text);
                LocalLicenseIDChanged?.Invoke(this, _LocalLicenseID);
                UpdateLocalLicenseID(_LocalLicenseID);
            }
               


            if (clsLicense.IsFoundLicense(_LocalLicenseID))
            {
                License = clsLicense.FindLicenseByLicenseID(_LocalLicenseID);
              
                if ((InterLicenseID=clsInternationalApplications.IsFoundInternationalID(_LocalLicenseID))>0)
                {
                    ctrDriverLicenseInfo1.ApplicationID = License.ApplicationID;
                    InternationalLicenseIDChanged?.Invoke(this, InterLicenseID);
                


                    _InternationalLicenseID = InterLicenseID;
                }
                else
                {
                    ctrDriverLicenseInfo1.ApplicationID = License.ApplicationID;
                   

                }



            }
            else
            {

                MessageBox.Show("Local License Not Found ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }



        }
        
        private void ctrInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
           
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

        }

        private void gbFilter_Enter(object sender, EventArgs e)
        {

        }

        private void ctrDriverLicenseInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
