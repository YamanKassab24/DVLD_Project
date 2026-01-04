using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DriverBusinessLayer;

namespace DVLD__Project
{
    public partial class frmListDriver : Form
    {
        public frmListDriver()
        {
            InitializeComponent();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            dgvDriverList.DataSource = clsDriver.FilterDrivers(cbFilter.SelectedItem.ToString(),txtFilter.Text);
            DgvRowsCount(dgvDriverList);
        }

        private void frmListDriver_Load(object sender, EventArgs e)
        {
            dgvDriverList.DataSource = clsDriver.GetAllDriver();

            DgvRowsCount(dgvDriverList);
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.SelectedIndex==0)
            {
                txtFilter.Visible = false;
            }
            else
            {
                txtFilter.Visible = true;
            }
        }
    }
}
