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
    public partial class frmTestTypes : Form
    {
        public frmTestTypes()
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

        private void frmTestTypes_Load(object sender, EventArgs e)
        {
            
            dgvTestTypesInfo.DataSource = clsTestType.GetAllTestTypes();
            DgvRowsCount(dgvTestTypesInfo);
            
        }

        private void dgvTestTypesInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateTestTypes frm = new frmUpdateTestTypes((int)dgvTestTypesInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dgvTestTypesInfo.DataSource = clsTestType.GetAllTestTypes();
        }
    }
}
