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
using System.IO;
using CountriesBusinessLayer;
namespace DVLD__Project
{
    public partial class frmAdd_Edit_Person : Form
    {
        private enum eMode {AddNew=0,Update=1 };
        private eMode Mode = eMode.AddNew;
        private int _PersonID ;
        private clsPerson _Person;
        private string destinationFolder = @"C:\DVLD IMG";
        public delegate void Databackevent(object sender, clsPerson Person);
        public Databackevent Databack;
            

        public frmAdd_Edit_Person(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            if(_PersonID == -1)
            {
                Mode = eMode.AddNew;
                lbPersonStatue.Text = "Add New Person";
                
            }
            else
            {
                Mode = eMode.Update;
                lbPersonStatue.Text = "Update Person";

            }

        }
        private void _FillCountriesInComboBox()
        {
            DataTable dpCountry = clsCountry.GetAllCountries();
                foreach(DataRow Row in dpCountry.Rows)
            {
                cbCountry.Items.Add(Row["CountryName"]);
            }

        }
        private void LoadData()
        {

            dTPDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            _FillCountriesInComboBox();
            cbCountry.SelectedIndex = 89;
            if (Mode == eMode.AddNew)
            {
                lbPersonStatue.Text = "Add New Person";
                _Person = new clsPerson();
                return;

            }

            _Person = clsPerson.FindPersonByID(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("This form will be closed because No Person with ID = " + _PersonID);
                this.Close();
                return;
            }
            lbPersonId.Text = _Person.PersonID.ToString();
            txtNationalNoNumber.Text = _Person.NationalNumber;
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtAddress.Text = _Person.Address;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Person.NationalityCountryID).CountryName);
            if (_Person.Gendor == 0)
            {
                rbMale.Checked = true;
                rbFemale.Checked = false;

            }
            else
            {
                rbMale.Checked =false;
                rbFemale.Checked = true;
            }
             if(_Person.ImagePath != "")
            {
                if(File.Exists(_Person.ImagePath))
                pbPhotoPirson.ImageLocation=_Person.ImagePath;

            }
            lbRemoveImage.Visible = (_Person.ImagePath != "");
        
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

           

            if (_Valdate())
            {
                if (!_HandlePersonImage())
                    return;

                int CountryID = clsCountry.Find(cbCountry.Text).CountryID;
                _Person.NationalNumber = txtNationalNoNumber.Text;
                _Person.FirstName = txtFirstName.Text;
                _Person.SecondName = txtSecondName.Text;
                _Person.ThirdName = txtThirdName.Text;
                _Person.LastName = txtLastName.Text;
                _Person.Address = txtAddress.Text;
                _Person.Email = txtEmail.Text;
                _Person.Phone = txtPhone.Text;
                _Person.NationalityCountryID = CountryID;
                _Person.DateOfBirth = dTPDateOfBirth.Value;
                if (rbMale.Checked == true)
                {
                    _Person.Gendor = 0;

                }
                if (rbFemale.Checked == true)
                {
                    _Person.Gendor = 1;

                }
                if (pbPhotoPirson.ImageLocation != null)
                    _Person.ImagePath = pbPhotoPirson.ImageLocation;
                else
                    _Person.ImagePath = "";

                if (_Person.Save())
                {
                    MessageBox.Show("Data Saved Successfuly");
                    Mode = eMode.Update;
                    lbPersonStatue.Text = "Update Person";
                    lbPersonId.Text = _Person.PersonID.ToString();
                }
                else
                {
                    MessageBox.Show("Error: Data Is not Saved Successfully.");
                }




            }
            else
            {
                MessageBox.Show("Fill Info Person", "Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
           
        }
        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath != pbPhotoPirson.ImageLocation)
            {
                if(_Person.ImagePath!="")
                {

                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch(IOException)
                    {

                    }

                }
                if(pbPhotoPirson.ImageLocation != null)
                {
                    string SourceImageFile = pbPhotoPirson.ImageLocation.ToString();
                    if(clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPhotoPirson.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;

                    }
                }
            }




            return true;




        }




        private void lbSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {

                string FilePath = openFileDialog1.FileName;
                if (FilePath != "")
                    lbRemoveImage.Visible = true;
                pbPhotoPirson.Load(FilePath);
          
                string fileName = Path.GetFileName(FilePath);

                string destinationPath = Path.Combine(destinationFolder, fileName);
                File.Copy(FilePath, destinationPath, true);
            }
        }

        private void lbRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            pbPhotoPirson.ImageLocation = null;

            if (rbMale.Checked)
                pbPhotoPirson.Image =Properties. Resources.Male_512;
            else
                pbPhotoPirson.Image = Properties.Resources.Female_512;

            lbRemoveImage.Visible = false;

        }

        private void frmAdd_Edit_Person_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        
                 
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            clsPerson person = clsPerson.FindPersonByID(_Person.PersonID);
            Databack?.Invoke(this, person);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            pbPhotoPirson.Image = Properties.Resources.Female_512;
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            pbPhotoPirson.Image = Properties.Resources.Male_512;
        }

        private void cbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }
        private bool _Valdate()
        {
            bool IsValid = true;
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {

               
                errorProvider1.SetError(txtFirstName, "FirstName Should have a Value");
                IsValid = false;
            }
            else
            {
               
                errorProvider1.SetError(txtFirstName, "");
            }
            if (!string.IsNullOrEmpty(txtEmail.Text) && !txtEmail.Text.EndsWith("@gmail.com"))
            {
                errorProvider1.SetError(txtEmail, "Email should end with @gmail.com");
                IsValid = false;
            }
            else
            {
                errorProvider1.SetError(txtEmail, ""); 
            }

            if (string.IsNullOrEmpty(txtNationalNoNumber.Text))
            {

                
                errorProvider1.SetError(txtNationalNoNumber, "National Number Should have a Value");
                IsValid = false;
            }
            else
            {
                
                errorProvider1.SetError(txtNationalNoNumber, "");
            }
            if (string.IsNullOrEmpty(txtSecondName.Text))
            {

               
                errorProvider1.SetError(txtSecondName, "SecondName Should have a Value");
                IsValid = false;
            }
            else
            {
                
                errorProvider1.SetError(txtSecondName, "");
            }
            if (string.IsNullOrEmpty(txtThirdName.Text))
            {

                
                errorProvider1.SetError(txtThirdName, "ThirdName Should have a Value");
                IsValid = false;
            }
            else
            {
                
                errorProvider1.SetError(txtThirdName, "");
            }
            if (string.IsNullOrEmpty(txtLastName.Text))
            {

                
                errorProvider1.SetError(txtLastName, "LastName Should have a Value");
                IsValid = false;
            }
            else
            {
                
                errorProvider1.SetError(txtLastName, "");
            }
            if (string.IsNullOrEmpty(txtNationalNoNumber.Text))
            {
                if (!txtEmail.Text.EndsWith("gmail.com"))
                {

                  
                    errorProvider1.SetError(txtEmail, "Email Should have gmail.com");
                    IsValid = false;
                }
                else
                {
                    
                    errorProvider1.SetError(txtEmail, "");
                }
                
            }
            if (string.IsNullOrEmpty(txtAddress.Text))
            {

                //e.Cancel = true;
                //txtAddress.Focus();
                errorProvider1.SetError(txtAddress, "Address Should have a Value");
                IsValid = false;
            }
            else
            {

                errorProvider1.SetError(txtAddress, "");
            }
            
            return IsValid;
        }
        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {

                //e.Cancel = true;
                //txtFirstName.Focus();
                errorProvider1.SetError(txtFirstName, "FirstName Should have a Value");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFirstName, "");
            }
        }

        private void txtFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtSecondName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtThirdName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

            }
        }

        private void txtEmail_Validated(object sender, EventArgs e)
        {
          
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmail.Text) && !txtEmail.Text.EndsWith("@gmail.com"))
            {
                errorProvider1.SetError(txtEmail, "Email should end with @gmail.com");
                
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }

        }

        private void txtNationalNoNumber_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNoNumber.Text))
            {

                //e.Cancel = false;
                //txtNationalNoNumber.Focus();
                errorProvider1.SetError(txtNationalNoNumber, "National Number Should have a Value");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNoNumber, "");
            }
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSecondName.Text))
            {

                //e.Cancel = true;
                //txtSecondName.Focus();
                errorProvider1.SetError(txtSecondName, "SecondName Should have a Value");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtThirdName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtThirdName.Text))
            {

                //e.Cancel = true;
                //txtThirdName.Focus();
                errorProvider1.SetError(txtThirdName, "ThirdName Should have a Value");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtThirdName, "");
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text))
            {

                //e.Cancel = true;
                //txtLastName.Focus();
                errorProvider1.SetError(txtLastName, "LastName Should have a Value");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text))
            {

                //e.Cancel = true;
                //txtAddress.Focus();
                errorProvider1.SetError(txtAddress, "Address Should have a Value");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAddress, "");
            }

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNationalNoNumber_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
