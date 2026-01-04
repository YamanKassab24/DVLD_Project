using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestTypesBusinessLayer;

namespace DVLD__Project
{
    public partial class frmUpdateTestTypes : Form
    {
        private int _TestTypeID = -1;
        private clsTestType _TestType = new clsTestType();
        public frmUpdateTestTypes(int TestType)
        {
            InitializeComponent();
            _TestTypeID = TestType;
            if(_TestTypeID!=-1)
            {
                _TestType = clsTestType.FindTestTypeByID(_TestTypeID);
            }


        }
        private void LoadData()
        {
            if(_TestType!=null)
            {
                lbTestTypeID.Text = _TestType.TestTypeID.ToString();
                txtTestTypeTitle.Text = _TestType.TestTypeTitle;
                txtDescription.Text = _TestType.TestTypeDescription;
                txtTestFees.Text = _TestType.TestFees.ToString();
            }


        }

        private void frmUpdateTestTypes_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (clsTestType.UpdateTestTypes(txtTestTypeTitle.Text,txtDescription.Text, Convert.ToDecimal(txtTestFees.Text), _TestTypeID))
            {
                MessageBox.Show("Data Saved Successfuly", "Update TestType", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Saved Field", "Update TestType", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
