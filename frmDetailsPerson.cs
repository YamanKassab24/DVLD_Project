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

namespace DVLD__Project
{
    public partial class DetailsPerson : Form
    {
      
        
        public DetailsPerson(clsPerson Person)
        {

            InitializeComponent();
            ctrPersonDetails1.PersonData = Person;

        }

        private void frmDetailsPerson_Load(object sender, EventArgs e)
        {
           
        }
        private void ctrPersonDetails1_Load(object sender, EventArgs e)
        {
            
        }

        private void ctrPersonDetails1_Load_1(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
