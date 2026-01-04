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
using Global_Class;
namespace DVLD__Project
{
    public partial class AddNewUser : Form
    {
        private enum eMode { AddNew = 0, Update = 1 };
        private eMode Mode = eMode.AddNew;
        private int _UserID;
        private clsUser _User;
        public AddNewUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            if (_UserID == -1)
            {
                Mode = eMode.AddNew;
                lbUserStatue.Text = "Add New User";

            }
            else
            {
                Mode = eMode.Update;
                lbUserStatue.Text = "Update User";

            }
        }
        private bool _Valdiate()
        {
            bool IsValdiate = true;

            if (string.IsNullOrEmpty(txtUserName.Text))
            {

                errorProvider1.SetError(txtUserName, "UserName Should have a Value");
                IsValdiate = false;
            }
            else
            {
               
                errorProvider1.SetError(txtUserName, "");
                if (!string.IsNullOrWhiteSpace(txtUserName.Text) )
                {
                    if(clsUser.IsFoundUserName(txtUserName.Text) && Mode==eMode.AddNew)
                    {
                        errorProvider1.SetError(txtUserName, "UserName Is Exist , chose another UserName ");
                        IsValdiate = false;

                    }


                }
                else
                {
                    errorProvider1.SetError(txtUserName, "");
                }
            }
            
            if (string.IsNullOrEmpty(txtPassword.Text))
            {

                errorProvider1.SetError(txtPassword,"txt Password should have a Value");
                IsValdiate = false;

            }
            else
            {
                errorProvider1.SetError(txtPassword,"");
            }


                if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {

                errorProvider1.SetError(txtConfirmPassword, "Confirm Password Should have a Value");
                IsValdiate = false;

            }
            else
            {

                if (txtConfirmPassword.Text != txtPassword.Text)
                {

                    errorProvider1.SetError(txtConfirmPassword, "Confirm Password must equal Password");
                    IsValdiate = false;

                }
                else
                {

                    errorProvider1.SetError(txtConfirmPassword, "");
                }
            }
           



            return IsValdiate;
        }
        private void frmAddNewUser_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {

            
       
        
            if (Mode == eMode.AddNew)
            {
                lbUserStatue.Text = "Add New User";
                _User = new clsUser();
                return;

            }

            _User = clsUser.FindUserByID(_UserID);
            
            if (_User == null)
            {
                MessageBox.Show("This form will be closed because No User with ID = " + _UserID);
                this.Close();
                return;
            }
            ctrPersonFilter1.PersonID = _User.PersonID;
            lbUserID.Text = _User.UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            
            
            if(_User.IsActive==true)
            {
                chbIsActive.Checked = true;
            }
            else
            {
                chbIsActive.Checked = false;
            }


        }
        private void ctrPersonFilter1_Load(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void ctrPersonFilter1_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(clsUser.IsFoundUserByPersonID(ctrPersonFilter1.PersonID)&&Mode==eMode.AddNew)
            {
                MessageBox.Show("Selected Person already has a User ,Chose another One","Select another Person ",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
            else
            {
                tabControl1.SelectedIndex = 1;
                //btnSave.Enabled = true;

            }
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _User.UserName = txtUserName.Text;
            _User.Password =clsGlobalClass.ComputeHash(  txtPassword.Text);
            _User.IsActive = (chbIsActive.Checked == true) ? true : false;
            _User.PersonID = ctrPersonFilter1.PersonID;


            if ((_Valdiate()))
            {
                if (_User.Save())
                {
                    MessageBox.Show("Data Saved Successfuly");

                    Mode = eMode.Update;
                    lbUserStatue.Text = "Update User";
                    lbUserID.Text = _User.UserID.ToString();

                }
                else
                {
                    MessageBox.Show("Error: Data Is not Saved Successfully.");
                }
            }
            else
            {
                MessageBox.Show("Fill User Info","User Info",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            
        }

        private void ctrPersonFilter1_Load_2(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            //btnSave.Enabled = false;
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                
                errorProvider1.SetError(txtConfirmPassword, "Confirm Password Should have a Value");

            }
            else
            {
               
                if (txtConfirmPassword.Text != txtPassword.Text)
                {
                   
                    errorProvider1.SetError(txtConfirmPassword,"Confirm Password must equal Password");
                }
                else
                {
                    
                    errorProvider1.SetError(txtConfirmPassword, "");
                }
            }
            

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {

                errorProvider1.SetError(txtUserName, "UserName Should have a Value");
                
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");

                if (!string.IsNullOrEmpty(txtUserName.Text) && clsUser.IsFoundUserName(txtUserName.Text))
                {

                    errorProvider1.SetError(txtUserName, "UserName Is Exist , chose another UserName ");


                }
                else
                {
                    errorProvider1.SetError(txtUserName, "");
                }
            }
            
        }
            
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtPassword.Text))
            {

                errorProvider1.SetError(txtPassword, "Password Should have a Value");

            }
            else
            {

                errorProvider1.SetError(txtPassword,"");
                
            }
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }
    }
}
