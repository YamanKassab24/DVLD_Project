using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserBusinessLayer;
using PersonBusinessLayer;

namespace DVLD__Project
{
    public partial class ctrUserDetails : UserControl
    {
        private int _UserID = -1;
        private clsUser _User = new clsUser();
        public int UserID
        {

            get
            {
                return _UserID;
            }
            set
            {
                _UserID = value;
                _User = clsUser.FindUserByID(_UserID);
                if(_User!=null)
                {
                    ctrPersonDetails1.PersonData = clsPerson.FindPersonByID(_User.PersonID);
                    _LoadData();
                }
                
            }

        }
        public ctrUserDetails()
        {
            InitializeComponent();
        }
        private void _LoadData()
        {

            lbUserID.Text = _User.UserID.ToString();
            lbUserName.Text = _User.UserName;
            if(_User.IsActive==true)
            {
                lbIsActive.Text = "Yes";
            }
            else
            {
                lbIsActive.Text = "No";
            }







        }
        private void ctrPersonDetails1_Load(object sender, EventArgs e)
        {

        }
    }
}
