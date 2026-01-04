using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using PersonBusinessLayer;

namespace DVLD__Project
{
    public partial class CtrAdd_Edit : UserControl
    {

        public int PersonID {
            set { PersonID = value; }
            get { return PersonID; }
                            }
        clsPerson Person = new clsPerson();

        public CtrAdd_Edit()
        {
            InitializeComponent();
            

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void CtrAdd_Edit_Load(object sender, EventArgs e)
        {
            rbMale.Checked = true;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            pbPhotoPirson.Image = Properties.Resources.Female_512;

        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.FindForm().Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            pbPhotoPirson.Image = Properties.Resources.Male_512;
        }

        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
       {
            if(!char.IsControl(e.KeyChar)&&!char.IsLetter(e.KeyChar)&& e.KeyChar!=' ')  
            {
                e.Handled = true;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
            }
        }

        private void lbRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPhotoPirson.ImageLocation = null;
            lbRemoveImage.Visible = false;
            if (rbMale.Checked == true)
            {
                pbPhotoPirson.Image = Properties.Resources.Male_512;

            }
            if(rbFemale.Checked ==true)
            {
                pbPhotoPirson.Image = Properties.Resources.Female_512;
            }
        }

        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    if(Person.Mode==clsPerson.eMode.AddNew)
        //    {


        //        Person.NationalNumber = txtNationalNoNumber.Text;
        //        Person.FirstName = txtFirstName.Text;
        //        Person.SecondName = txtSecondName.Text;
        //        Person.ThirdName = txtThirdName.Text;
        //        Person.LastName = txtLastName.Text;
        //        Person.Address = txtAddress.Text;
        //        Person.Email = txtEmail.Text;
        //        Person.Phone = txtPhone.Text;
        //        Person.ImagePath = pbPhotoPirson.ImageLocation;
        //        Person.DateOfBirth = dTPDateOfBirth.Value;
        //        if (rbMale.Checked == true)
        //        {
        //            Person.Gendor = 0;

        //        }
        //        if (rbFemale.Checked == true)
        //        {
        //            Person.Gendor = 1;

        //        }

        //        Person.NationalityCountryID = 90;
        //        if (Person.Save())
        //        {
        //            MessageBox.Show("Added Successfuly");
        //            Person = clsPerson.FindPersonByID(Person.PersonID);
        //            lbPersonId.Text = Person.PersonID.ToString();
        //            lbPersonStatue.Text = "Update Person";


        //        }
        //        else
        //        {
        //            MessageBox.Show("Added Field");

        //        }
               





        //        }
        //    if (Person.Mode == clsPerson.eMode.Update)
        //    {


        //        txtNationalNoNumber.Text = Person.NationalNumber;
        //        txtFirstName.Text = Person.FirstName;
        //        txtSecondName.Text = Person.SecondName;
        //        txtThirdName.Text = Person.ThirdName;
        //        txtLastName.Text = Person.LastName;
        //        txtAddress.Text = Person.Address;
        //        txtEmail.Text = Person.Email;
        //        txtPhone.Text = Person.Phone;
        //        pbPhotoPirson.ImageLocation = Person.ImagePath;
        //        if (Person.Gendor == 0)
        //        {

        //            rbMale.Checked = true;
        //        }
        //        if (Person.Gendor == 1)
        //        {

        //            rbFemale.Checked = true;
        //        }

        //        Person.NationalityCountryID = 90;


        //        Person.NationalNumber = txtNationalNoNumber.Text;
        //        Person.FirstName = txtFirstName.Text;
        //        Person.SecondName = txtSecondName.Text;
        //        Person.ThirdName = txtThirdName.Text;
        //        Person.LastName = txtLastName.Text;
        //        Person.Address = txtAddress.Text;
        //        Person.Email = txtEmail.Text;
        //        Person.Phone = txtPhone.Text;
        //        Person.ImagePath = pbPhotoPirson.ImageLocation;
        //        if (rbMale.Checked == true)
        //        {
        //            Person.Gendor = 0;

        //        }
        //        if (rbFemale.Checked == true)
        //        {
        //            Person.Gendor = 1;

        //        }

        //        Person.NationalityCountryID = 90;
        //        if (Person.Save())
        //        {
        //            MessageBox.Show("Added Successfuly");



        //        }
        //        else
        //        {
        //            MessageBox.Show("Added Field");

        //        }





        //    }
           

            

        //}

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

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {

        }
    }
    }
