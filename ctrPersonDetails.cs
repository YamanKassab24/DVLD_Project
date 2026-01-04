using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PersonBusinessLayer;
using CountriesBusinessLayer;
namespace DVLD__Project
{
    public partial class ctrPersonDetails : UserControl
    {


        private clsPerson _Person = new clsPerson();

        public clsPerson PersonData
    {
        get { 
                return _Person;
            }
        set
        {
              
            _Person = value;
                LoadData();
            }
    }
        public ctrPersonDetails()
        {
            InitializeComponent();
            
        }
        private void LoadData()
        {
            if (_Person != null)
            {
                _Person = clsPerson.FindPersonByID(_Person.PersonID);
                if(_Person==null)
                {
                    return;
                }
                groupBox1.Enabled = true;
                lbPersonID.Text = _Person.PersonID.ToString();
                lbName.Text = $"{_Person.FirstName} {_Person.SecondName} {_Person.ThirdName} {_Person.LastName}";
                lbNationalNO.Text = _Person.NationalNumber;
                lbGendor.Text = (_Person.Gendor == 0) ? "M" : "F";

                pbPhotoPirson.Image = (_Person.Gendor == 0)
                    ? Properties.Resources.Male_512
                    : Properties.Resources.Female_512;

                lbAddress.Text = _Person.Address ?? "N/A";
                lbEmail.Text = _Person.Email ?? "N/A";
                lbPhone.Text = _Person.Phone ?? "N/A";

                if (!string.IsNullOrEmpty(_Person.ImagePath))
                {
                    pbPhotoPirson.ImageLocation = _Person.ImagePath;
                }

                lbDateOfBirth.Text = _Person.DateOfBirth != null ? _Person.DateOfBirth.ToShortDateString() : "N/A";

                var country = clsCountry.Find(_Person.NationalityCountryID);
                lbCountry.Text = country != null ? country.CountryName : "Unknown";
            }
            else
            {
                groupBox1.Enabled = false;
                DataDefault();
            }
          
        }
        void DataDefault()
        {
            string Defult ="[????]";
            lbPersonID.Text = Defult;
            lbName.Text = Defult;
            lbNationalNO.Text = Defult;
            lbPhone.Text = Defult;
            lbEmail.Text = Defult;
            lbAddress.Text = Defult;
            lbGendor.Text = Defult;
            lbCountry.Text = Defult;
            lbDateOfBirth.Text = Defult;
            pbPhotoPirson.Image = Properties.Resources.Male_512;
         






        }
        private void ctrPersonDetails_Load(object sender, EventArgs e)
        {
           

        }
        

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lbPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAdd_Edit_Person frm = new frmAdd_Edit_Person(_Person.PersonID);
            frm.Databack += frmDataBack;
            frm.ShowDialog();
        }
        public void frmDataBack(object sender,clsPerson Person)
        {
            _Person = Person;
            LoadData();

        }
    }
}
