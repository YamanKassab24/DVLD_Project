using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD__Project
{
    public partial class frmLocalDrivingLicenseInfo : Form
    {
        int _LocalDrivingLicenseId=-1;
        public frmLocalDrivingLicenseInfo(int LocalDrivingLicenseID)
        {
            InitializeComponent();
            _LocalDrivingLicenseId = LocalDrivingLicenseID;

        }

        private void frmLocalDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrApplicationInfo1.LocalDrivingLicenseID = _LocalDrivingLicenseId;
        }
    }
}
