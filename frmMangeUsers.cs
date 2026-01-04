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
namespace DVLD__Project
{
    public partial class MangeUsers : Form
    {
        public MangeUsers()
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
        private void frmMangeUsers_Load(object sender, EventArgs e)
        {
            dgvUserInfo.DataSource = clsUser.GetAllUsers();
            DgvRowsCount(dgvUserInfo);
            cbFilter.SelectedIndex = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (txtFilter.Text != "")
            {
                dgvUserInfo.DataSource = clsUser.FilterUserInfo(cbFilter.Text, txtFilter.Text);
                DgvRowsCount(dgvUserInfo);
            }
            else
            {
                dgvUserInfo.DataSource = clsUser.GetAllUsers();
                DgvRowsCount(dgvUserInfo);

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = false;
            }
            else
            {
                txtFilter.Visible = true;
                if (cbFilter.SelectedIndex==5)
                {
                    cbIsActive.SelectedIndex = 0;
                    txtFilter.Visible = false;
                    cbIsActive.Visible = true;
                }
                else
                {
                    txtFilter.Visible = true;
                    cbIsActive.Visible = false;

                }
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "UserID" || cbFilter.Text == "PersonID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddNewUser frm = new AddNewUser(-1);
            frm.ShowDialog();
            dgvUserInfo.DataSource = clsUser.GetAllUsers();
        }

        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewUser frm = new AddNewUser(-1);
            frm.ShowDialog();
            dgvUserInfo.DataSource = clsUser.GetAllUsers();
        }

        private void editUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewUser frm = new AddNewUser((int)dgvUserInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dgvUserInfo.DataSource = clsUser.GetAllUsers();
        }

        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(clsUser.DeleteUser((int)dgvUserInfo.CurrentRow.Cells[0].Value))
            {
                dgvUserInfo.DataSource = clsUser.GetAllUsers();
            }
            else
            {
                MessageBox.Show("Cannot Delete User ");
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbIsActive.SelectedIndex==0)
            {
                dgvUserInfo.DataSource = clsUser.GetAllUsers();
                DgvRowsCount(dgvUserInfo);
            }
            else if(cbIsActive.SelectedIndex == 1)
            {
                dgvUserInfo.DataSource = clsUser.FilterUserInfo(cbFilter.Text,"1");
                DgvRowsCount(dgvUserInfo);

            }
            else
            {
                dgvUserInfo.DataSource = clsUser.FilterUserInfo(cbFilter.Text, "0");
                DgvRowsCount(dgvUserInfo);
            }
        }

        private void showUserDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserDetails frm = new frmUserDetails((int)dgvUserInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePasswordUser frm = new ChangePasswordUser((int)dgvUserInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
