using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ApplicationTypesBusinessLayer;

namespace DVLD__Project
{
    public partial class frmUpdateApplicationTypes : Form
    {
        private int _ApplicationTypeID = -1;
        private clsApplicationTypes _ApplicationType = new clsApplicationTypes();
        public frmUpdateApplicationTypes(int ApplicationTypeID)
        {
            _ApplicationTypeID = ApplicationTypeID;
            if (_ApplicationTypeID != -1)
            {
                _ApplicationType = clsApplicationTypes.FindApplicationTypeByID(_ApplicationTypeID);

            }
            InitializeComponent();
            

        }

        private void frmUpdateApplicationTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
        private void _LoadData()
        {
            if (_ApplicationType != null)
            {
                lbApplicationTypeID.Text = _ApplicationType.ApplicationTypeID.ToString();
                txtApplicationTypeTitle.Text = _ApplicationType.ApplicationTypeTitle;
                txtApplicationFees.Text = _ApplicationType.ApplicationFees.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(clsApplicationTypes.UpdateApplicationTypes(txtApplicationTypeTitle.Text,Convert.ToDecimal( txtApplicationFees.Text),_ApplicationTypeID))
                {
                MessageBox.Show("Data Saved Successfuly", "Update ApplicationType",MessageBoxButtons.OK,MessageBoxIcon.Information);
               }
            else
            {
                MessageBox.Show("Data Saved Field", "Update ApplicationType", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void txtApplicationFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

            }
        }
    }
}
