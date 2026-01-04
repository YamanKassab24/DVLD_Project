using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LIcenseBusinessLayer;

namespace DVLD__Project
{
    public partial class frmLicenseHistory : Form
    {
        int _PersonID=-1;
        public frmLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }
        private void DgvRowsCount(DataGridView dgv)
        {
            int rowCount = dgv.Rows.Count;
            if (dgv.AllowUserToAddRows)
            {
                if (rowCount > 0)
                    rowCount--;
            }
            lbCountRecord.Text = rowCount.ToString();

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            ctrPersonFilter1.PersonID = _PersonID;
            dgvLocalDrivingLicense.DataSource = clsLicense.GetLocalDrivingLicense(_PersonID );
            dgvInterNationalDrivingLicense.DataSource = clsLicense.GetInterNationalDrivingLicense(_PersonID );
            DgvRowsCount(dgvLocalDrivingLicense);


            int rowCount = dgvInterNationalDrivingLicense.Rows.Count;
            if (dgvInterNationalDrivingLicense.AllowUserToAddRows)
            {
                if (rowCount > 0)
                    rowCount--;
            }
            lbInternationalcountRecord.Text = rowCount.ToString();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicenseInfo frm = new ShowLicenseInfo((int)dgvLocalDrivingLicense.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmInternationaDriverInfo frm = new frmInternationaDriverInfo((int)dgvInterNationalDrivingLicense.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
