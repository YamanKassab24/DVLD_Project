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
using DriverBusinessLayer;
using System.IO;
using Microsoft.Win32;
using Global_Class;

namespace DVLD__Project
{
    public partial class frmLoginScreen : Form
    {
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (clsUser.IsFoundUserName(txtLoginUserName.Text))
            {
                clsUser User1 = new clsUser();
                User1 = clsUser.FindUserByUserName(txtLoginUserName.Text);
                if(checkBox1.Checked)
                {

                    RememberUsernameAndPassword(txtLoginUserName.Text.Trim(), txtLoginPassword.Text.Trim());
                }
                else
                {
                    RememberUsernameAndPassword("", "");

                }
                if (User1.UserName == txtLoginUserName.Text && User1.Password ==clsGlobalClass.ComputeHash( txtLoginPassword.Text) )
                {
                    if(User1.IsActive)
                    {
                        MainForm frm = new MainForm(User1, this);

                        frm.Show();
                        this.Hide();

                    }
                    else
                    {
                        MessageBox.Show( "This User Is Not Active", "Error");
                    }
                   

                }
                else
                {
                    MessageBox.Show("ErrorPassword Or UserName");
                }
            }
            else
            {
                MessageBox.Show("ErrorPassword Or UserName");
            }

           
        }
        public static bool GetStoredCredential(ref string Username, ref string Password)
        {

            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\LoginInfo";
            string KEYName = "UserName";
            string KEYName2 = "Password";


            //this will get the stored username and password and will return true if found and false if not found.
            try
            {

                string value1_UserName = Registry.GetValue(KeyPath, KEYName, null) as string;
                string value2_Password = Registry.GetValue(KeyPath, KEYName2, null) as string;

                if(value1_UserName!=null && value1_UserName!="")
                {

                    Username = value1_UserName;
                }
                else
                {
                    return false ;
                }
                if(value2_Password!=null && value2_Password != "")
                {
                    Password = value2_Password;
                }
                else
                {
                    return false;
                }
                ////gets the current project's directory
                //string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                //// Path for the file that contains the credential.
                //string filePath = currentDirectory + "\\data.txt";

                //// Check if the file exists before attempting to read it
                //if (File.Exists(filePath))
                //{
                //    // Create a StreamReader to read from the file
                //    using (StreamReader reader = new StreamReader(filePath))
                //    {
                //        // Read data line by line until the end of the file
                //        string line;
                //        while ((line = reader.ReadLine()) != null)
                //        {
                //            Console.WriteLine(line); // Output each line of data to the console
                //            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                //            Username = result[0];
                //            Password = result[1];
                //        }
                //        return true;
                //    }
                //}
                //else
                //{
                //    return false;
                //}
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }



        public static bool RememberUsernameAndPassword(string Username, string Password)
        {

            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\LoginInfo";
            string KEYName = "UserName";
            string KEYValue = Username;
            string KEYName2 = "Password";
            string KEYValue2 = Password ;
            try
            {

                Registry.SetValue(KeyPath, KEYName, KEYValue, RegistryValueKind.String);
                Registry.SetValue(KeyPath, KEYName2, KEYValue2, RegistryValueKind.String);

               //this will get the current project directory folder.
                //string currentDirectory = System.IO.Directory.GetCurrentDirectory();


                //// Define the path to the text file where you want to save the data
                //string filePath = currentDirectory + "\\data.txt";

                ////incase the username is empty, delete the file
                //if (Username == "" && File.Exists(filePath))
                //{
                //    File.Delete(filePath);
                //    return true;

                //}

                //// concatonate username and passwrod withe seperator.
                //string dataToSave = Username + "#//#" + Password;

                //// Create a StreamWriter to write to the file
                //using (StreamWriter writer = new StreamWriter(filePath))
                //{
                //    // Write the data to the file
                //    writer.WriteLine(dataToSave); 




                return true;
                }
  
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLoginPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            string UserName = "";
            string Password = "";
            if(GetStoredCredential(ref UserName,ref Password))
            {
                txtLoginUserName.Text = UserName;
                txtLoginPassword.Text = Password;
                checkBox1.Checked = true;

            }
            else
                checkBox1.Checked = false;
     
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
