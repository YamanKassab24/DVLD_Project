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
    public partial class frmManageApplicationTypes : Form
    {
        
        public frmManageApplicationTypes()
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

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            dgvApplicationTypesInfo.DataSource = clsApplicationTypes.GetAllApplicationTypes();
            DgvRowsCount(dgvApplicationTypesInfo);
        }

        private void editApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateApplicationTypes frm = new frmUpdateApplicationTypes((int)dgvApplicationTypesInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dgvApplicationTypesInfo.DataSource = clsApplicationTypes.GetAllApplicationTypes();
        }
    }
}
