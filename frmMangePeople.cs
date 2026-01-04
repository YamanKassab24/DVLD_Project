using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PersonBusinessLayer;
using CountriesBusinessLayer;
using System.IO;
namespace DVLD__Project
{
    public partial class frmMangePeople : Form
    {
        public frmMangePeople()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_Person frm = new frmAdd_Edit_Person(-1);
            frm.ShowDialog();
            dgvPersonInfo.DataSource = clsPerson.GetAllPersons();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           dgvPersonInfo.DataSource=  clsPerson.GetAllPersons();
            DgvRowsCount(dgvPersonInfo);
           

        }
        private void DgvRowsCount(DataGridView dgv)
        {
            int rowCount = dgv.Rows.Count;
            if (dgv.AllowUserToAddRows)
            {
                if(rowCount>0)
                rowCount--;
            }
            lbCountRecord.Text = rowCount.ToString();

        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to Delete Person With ID : " + (int)dgvPersonInfo.CurrentRow.Cells[0].Value, "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                int PersonID = (int)dgvPersonInfo.CurrentRow.Cells[0].Value;
                string PersonImage = clsPerson.FindPersonByID(PersonID).ImagePath;

                if (clsPerson.DeletePerson((int)dgvPersonInfo.CurrentRow.Cells[0].Value))
                {
                    if (PersonImage != null)
                    {
                        File.Delete(PersonImage);
                    }
                    dgvPersonInfo.DataSource = clsPerson.GetAllPersons();
                }
                else
                {
                    MessageBox.Show("Cannot Delete Person because Person Connected", "Delete Person");
                }
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_Person frm = new frmAdd_Edit_Person((int)dgvPersonInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dgvPersonInfo.DataSource = clsPerson.GetAllPersons();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (txtFilter.Text != "")
            {
                dgvPersonInfo.DataSource = clsPerson.FilterPersonInfo(cbFilter.Text, txtFilter.Text);
                DgvRowsCount(dgvPersonInfo);
            }
            else
            {
                dgvPersonInfo.DataSource = clsPerson.GetAllPersons();
                DgvRowsCount(dgvPersonInfo);

            }
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Phone"||cbFilter.Text=="PersonID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;

                }
            }
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_Person frm = new frmAdd_Edit_Person(-1);
            frm.ShowDialog();
            dgvPersonInfo.DataSource = clsPerson.GetAllPersons();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPerson Person = new clsPerson();
            Person = clsPerson.FindPersonByID((int)dgvPersonInfo.CurrentRow.Cells[0].Value);
            DetailsPerson frm =new DetailsPerson(Person);
            frm.ShowDialog();
            dgvPersonInfo.DataSource = clsPerson.GetAllPersons();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbCountRecord_Click(object sender, EventArgs e)
        {

        }
    }
}
