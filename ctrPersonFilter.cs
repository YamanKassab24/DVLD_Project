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
using UserBusinessLayer;

namespace DVLD__Project
{
    public partial class ctrPersonFilter : UserControl
    {
        public ctrPersonFilter()
        {
            InitializeComponent();
        }
        private int _PersonID=-1;
        clsPerson _Person = new clsPerson();
       
        public int PersonID
        { 
            get
            {
                return _PersonID;
            }
            set
            {

                _PersonID = value;
                _Person = clsPerson.FindPersonByID(_PersonID);
                ctrPersonDetails1.PersonData = _Person;
                if(_PersonID!=-1)
                {
                    gbFind.Enabled = false;

                }
            }
        }
        public int PersonIDUpdate
        {
            get
            {
                return _PersonID;
            }
            set
            {

                _PersonID = value;
                _Person = clsPerson.FindPersonByID(_PersonID);
                ctrPersonDetails1.PersonData = _Person;
                if (_PersonID != -1)
                {
                    gbFind.Enabled = true;

                }
            }
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterPerson.Text == "Phone" || cbFilterPerson.Text == "PersonID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;

                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (clsPerson.IsFoundPerson(cbFilterPerson.Text, txtFilterPerson.Text))
            {
                
                clsPerson Person = new clsPerson();
                _PersonID = clsPerson.FindPerson(cbFilterPerson.Text, txtFilterPerson.Text);
                
                Person = clsPerson.FindPersonByID(_PersonID);
                ctrPersonDetails1.PersonData = Person;
                
            }
            else
            {
                ctrPersonDetails1.PersonData = null;

                MessageBox.Show("Person Not Found");
            }
        }

        private void cbFilterPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterPerson.SelectedIndex == 0)
            {
                txtFilterPerson.Visible = false;
            }
            else
            {
                txtFilterPerson.Visible = true;

            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_Person frm = new frmAdd_Edit_Person(-1);
            frm.Databack += frmDatabacks;
            frm.ShowDialog();
        }
        public void frmDatabacks(object sender,clsPerson Person)
        {
            if(Person!=null)
            {
                PersonID = Person.PersonID;
                txtFilterPerson.Text = Person.PersonID.ToString();
                gbFind.Enabled = false;
            }
            
        }

        private void ctrPersonFilter_Load(object sender, EventArgs e)
        {
           
        }
    }
}
