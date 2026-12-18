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
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            if (userName.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Please enter your user name and password.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserServices loggedInUser;
            UserServices.enLoginResult result = UserServices.Login(userName, password, out loggedInUser);

            if (result == UserServices.enLoginResult.Success)
            {
                Session.CurrentUser = loggedInUser;
                this.DialogResult = DialogResult.OK;
            }
            else if (result == UserServices.enLoginResult.Inactive)
            {
                MessageBox.Show("Your account is not active. Please contact your administrator.", "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            else
            {
                MessageBox.Show("Invalid user name or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

    }
}
