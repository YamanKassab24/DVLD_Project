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
using UserBusinessLayer;

namespace DVLD__Project
{
    public partial class ChangePasswordUser : Form
    {
        private int _UserID=-1;
        public ChangePasswordUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            ctrUserDetails1.UserID = _UserID;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool _Valdite()
        {
            bool IsValid = true;


            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                errorProvider1.SetError(txtCurrentPassword, "Current Password should have a Value");
                IsValid = false;
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
                if (!string.IsNullOrWhiteSpace(txtCurrentPassword.Text) && (txtCurrentPassword.Text != clsUser.GetPasswordByUserID(_UserID)))
                {
                    errorProvider1.SetError(txtCurrentPassword, "Current Password is wrong ");
                    IsValid = false;

                }
                else
                {
                    errorProvider1.SetError(txtCurrentPassword, "");

                }
            }
            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                errorProvider1.SetError(txtNewPassword, "New Password should have a Value");
                IsValid = false;

            }
            else
            {
                errorProvider1.SetError(txtNewPassword, "");

            }
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirm Password should have a Value");
                IsValid = false;

            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                if (!string.IsNullOrWhiteSpace(txtConfirmPassword.Text) && (txtConfirmPassword.Text != txtNewPassword.Text))
                {
                    errorProvider1.SetError(txtConfirmPassword, "Confirm Password must equal New Password");
                    IsValid = false;

                }
                else
                {
                    errorProvider1.SetError(txtConfirmPassword, "");

                }
            }
            return IsValid;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Valdite())
            {
                if (clsUser.UpdateUserPassword(txtConfirmPassword.Text, _UserID))
                {
                    if(MessageBox.Show("Data Saved Successfuly", "Change Password",MessageBoxButtons.OK)==DialogResult.OK)
                    {
                        this.Close();
                    }
                    
                }
                else
                {
                    MessageBox.Show("Data Saved Field", "Change Password");
                }
            }
            else
            {
                    MessageBox.Show("Fill User Password info", " Change Password ",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
        }

        private void ctrUserDetails1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
      
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                errorProvider1.SetError(txtCurrentPassword, "Current Password should have a Value");
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
                if (!string.IsNullOrWhiteSpace(txtCurrentPassword.Text) && (txtCurrentPassword.Text != clsUser.GetPasswordByUserID(_UserID)))
                {
                    errorProvider1.SetError(txtCurrentPassword, "Current Password is wrong ");

                }
                else
                {
                    errorProvider1.SetError(txtCurrentPassword, "");

                }
            }
            
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtNewPassword.Text))
            {
                errorProvider1.SetError(txtNewPassword,"New Password should have a Value");
            }
            else
            {
                errorProvider1.SetError(txtNewPassword, "");

            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirm Password should have a Value");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                if(!string.IsNullOrWhiteSpace(txtConfirmPassword.Text) && (txtConfirmPassword.Text !=txtNewPassword.Text))
                {
                    errorProvider1.SetError(txtConfirmPassword, "Confirm Password must equal New Password");
                }
                else
                {
                    errorProvider1.SetError(txtConfirmPassword, "");

                }
            }
        }

        private void ChangePasswordUser_Load(object sender, EventArgs e)
        {

        }
    }
}
