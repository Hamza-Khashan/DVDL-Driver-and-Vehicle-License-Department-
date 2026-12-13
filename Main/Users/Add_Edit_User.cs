using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;

namespace Main
{
    public partial class Add_Edit_User : Form
    {
        private enum enMode { AddNew, Update }
        private enMode _Mode;
        private readonly int _UserID;
        private UserServices _Service;
        public Add_Edit_User(int userID)
        {
            InitializeComponent();
            _UserID = userID;
            _Mode = userID == -1 ? enMode.AddNew : enMode.Update;
        }
        private void Add_Edit_User_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                _Service = new UserServices();
                lblTitle.Text = "Add New User";
                chkIsActive.Checked = true;
                return;
            }

            _Service = UserServices.Find(_UserID);
            if (_Service == null)
            {
                MessageBox.Show("This user no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtUserName.Text = _Service.User.UserName;
            chkIsActive.Checked = _Service.User.IsActive;
            ctrlPersonDetailsWithFilter1.LoadPerson(_Service.User.PersonID);
            _ShowUpdateView();
        }
        private void _ShowUpdateView()
        {
            lblTitle.Text = "Update User";
            lblUserID.Text = _Service.User.UserID.ToString();
            ctrlPersonDetailsWithFilter1.FilterEnabled = false;
            pnlPassword.Visible = false;
        }

        // ---------- Validation ----------

        private bool _PersonIsValidForNewUser()
        {
            int personID = ctrlPersonDetailsWithFilter1.PersonID;

            if (personID == -1)
            {
                MessageBox.Show("Please select a person first.", "Person Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (UserServices.IsPersonAlreadyUser(personID, -1))
            {
                MessageBox.Show("This person is already a user. Please select another person.", "Already a User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool _ValidateInput()
        {
            errorProvider1.Clear();

            if (_Mode == enMode.AddNew && !_PersonIsValidForNewUser())
            {
                tabControl1.SelectedTab = tpPersonInfo;
                return false;
            }

            bool valid = true;
            string userName = txtUserName.Text.Trim();

            if (userName.Length == 0)
                valid = _SetError(txtUserName, "User name is required.");
            else if (UserServices.IsUserNameExist(userName, _Service.User.UserID))
                valid = _SetError(txtUserName, "This user name is already taken.");

            if (_Mode == enMode.AddNew)
            {
                if (txtPassword.Text.Length < 4)
                    valid = _SetError(txtPassword, "Password must be at least 4 characters.");

                if (txtConfirmPassword.Text != txtPassword.Text)
                    valid = _SetError(txtConfirmPassword, "Passwords do not match.");
            }

            if (!valid)
                tabControl1.SelectedTab = tpLoginInfo;

            return valid;
        }

        // Shows the error next to the control and returns false.
        private bool _SetError(Control control, string message)
        {
            errorProvider1.SetError(control, message);
            return false;
        }

        // ---------- Events ----------
        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (_Mode == enMode.AddNew && e.TabPage == tpLoginInfo && !_PersonIsValidForNewUser())
                e.Cancel = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tpLoginInfo;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidateInput())
                return;

            bool isNew = _Mode == enMode.AddNew;

            _Service.User.UserName = txtUserName.Text.Trim();
            _Service.User.IsActive = chkIsActive.Checked;
            if (isNew)
                _Service.User.PersonID = ctrlPersonDetailsWithFilter1.PersonID;

            if (!_Service.Save(isNew ? txtPassword.Text : null))
            {
                MessageBox.Show("Failed to save the user.", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("User saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _Mode = enMode.Update;
            _ShowUpdateView();
        }
    }
}
