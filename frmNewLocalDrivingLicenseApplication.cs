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
using PersonBusinessLayer;
using ApplicationsBusinessLayer;
using LicenseClassesBussinessLayer;
using LocalDrivingLicenseApplicationsBusinessLayer;
using ApplicationTypesBusinessLayer;

namespace DVLD__Project
{
    public partial class frmNewLocalDrivingLicenseApplication : Form
    {

        clsUser _User = new clsUser();
        private enum eMode { AddNew = 0, Update = 1 };
        private eMode Mode = eMode.AddNew;
        private int _ApplicationID=-1;
        private clsApplicationBusinessLayer _Application;
        int _LDLID = -1;
        clsLocalDrivingLicenseApplications _LDL = new clsLocalDrivingLicenseApplications();
        public frmNewLocalDrivingLicenseApplication(clsUser User,int L_D_LID)
        {
            InitializeComponent();

            _LDLID = L_D_LID;

            if (_LDLID==-1)
            {

                Mode = eMode.AddNew;
                lbApplicationStatue.Text = "New Local Driving License Application ";

            }
            else
            {
                Mode = eMode.Update;

                _LDL = clsLocalDrivingLicenseApplications.Find(L_D_LID);
                _ApplicationID = _LDL.ApplicationID;

                 //lbDlApplicationID.Text= _Application.ApplicationID.ToString();
                lbApplicationStatue.Text = "Update Local Driving License Application ";
            }


            _User = User;
        }

        private void frmNewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            LoadData();
        }
 

        private void LoadData()
        {


            _FillLicensesClassInComboBox();
            cbLicensesClass.SelectedIndex = 0;
            if (Mode == eMode.AddNew)
            {
                lbApplicationStatue.Text = "New Local Driving License Application";
                _Application = new clsApplicationBusinessLayer();
                lbApplicationDate.Text = _Application.ApplicationDate.ToShortDateString();
                lbApplicationFees.Text =clsApplicationTypes.FindApplicationTypeByID(1).ApplicationFees.ToString();
                lbCreateByUser.Text = _User.UserName;
                return;

            }

            _Application = clsApplicationBusinessLayer.FinApplicationByID(_ApplicationID);

            if (_Application == null)
            {
                MessageBox.Show("This form will be closed because No Application with ID = " + _ApplicationID);
                this.Close();
                return;
            }
            clsLocalDrivingLicenseApplications LDLA = new clsLocalDrivingLicenseApplications();
            LDLA = clsLocalDrivingLicenseApplications.FindbyApplicationID(_ApplicationID);
            clsLicenseClassesBusinessLayer LCB = new clsLicenseClassesBusinessLayer();
            LCB = clsLicenseClassesBusinessLayer.Find(LDLA.LicenseClassesID);


            lbApplicationDate.Text = _Application.ApplicationDate.ToShortDateString();
            lbApplicationFees.Text = _Application.PaidFees.ToString();
            lbCreateByUser.Text = _User.UserName;
            lbDlApplicationID.Text = _Application.ApplicationID.ToString();
            cbLicensesClass.SelectedIndex = cbLicensesClass.FindString(LCB.ClassName);
            ctrPersonFilter1.PersonIDUpdate = _Application.ApplicantPersonID;



        }


        private void _FillLicensesClassInComboBox()
        {
            DataTable dpLicensesClass = clsLicenseClassesBusinessLayer.GetAllLicenseClasses();
            foreach (DataRow Row in dpLicensesClass.Rows)
            {
                cbLicensesClass.Items.Add(Row["ClassName"]);
            }

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tabControl1.SelectedIndex == 1)
            {
                btnSave.Enabled = true;
            }
        }
        private  bool _AddNewLocalDrivingApplication(int ApplicationID,int LicenseClassID)
        {
            bool RowAffected = false;
            clsLocalDrivingLicenseApplications LDL = new clsLocalDrivingLicenseApplications();
            LDL.ApplicationID = ApplicationID;
            LDL.LicenseClassesID = LicenseClassID;
           RowAffected = LDL.Save();
            return RowAffected;
        }
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            int LicenseClassID = clsLicenseClassesBusinessLayer.Find(cbLicensesClass.Text).LicenseClassesID;
            _Application.ApplicantPersonID = ctrPersonFilter1.PersonID;
            _Application.ApplicationDate = DateTime.Now;
            _Application.ApplicationStatus = 1;
            _Application.PaidFees = clsApplicationTypes.FindApplicationTypeByID(1).ApplicationFees;
            _Application.CreatedByUserID = _User.UserID;
            _Application.LastStatusDate = DateTime.Now;
            _Application.ApplicationTypeID = 1;
            if(clsLocalDrivingLicenseApplications.IsFoundLocalDrivingLicense(_Application.ApplicantPersonID,LicenseClassID))
            {
                int ApplicationID = clsLocalDrivingLicenseApplications.GetApplicationIDFoundInLocalDrivingLicense(_Application.ApplicantPersonID, LicenseClassID);
                MessageBox.Show("chose another License class,The selected Person Already\n" +
                    " have an active Application for The selected Class with ID = "+ ApplicationID, "Erroe");
                return;

            }
            if (_Application.Save())
            {
                MessageBox.Show("Data Saved Successfuly");

                Mode = eMode.Update;
                lbApplicationStatue.Text = "Update Local Driving License Application";
                lbDlApplicationID.Text = _Application.ApplicationID.ToString();
             
                 _LDL.ApplicationID = _Application.ApplicationID;
                _LDL.LicenseClassesID = LicenseClassID;
                _LDL.Save();


            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.");
            }
        }

        private void lbApplicationStatue_Click(object sender, EventArgs e)
        {

        }
    }
}
