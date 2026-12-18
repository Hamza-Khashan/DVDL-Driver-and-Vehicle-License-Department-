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
    public partial class Change_Password : Form
    {
        private readonly int _UserID;

        public Change_Password(int userID)
        {
            InitializeComponent();
            _UserID = userID;
        }

        private void Change_Password_Load(object sender, EventArgs e)
        {
            UserServices user = UserServices.Find(_UserID);

            if (user == null)
            {
                MessageBox.Show("This user no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblUserID.Text = user.User.UserID.ToString();
            lblUserName.Text = user.User.UserName;
        }

        private bool _ValidateInput()
        {
            errorProvider1.Clear();
            bool isValid = true;

            // Current password
            if (txtCurrentPassword.Text.Length == 0)
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password is required.");
                isValid = false;
            }
            else
            {
                bool currentIsCorrect = UserServices.IsPasswordCorrect(_UserID, txtCurrentPassword.Text);

                if (currentIsCorrect == false)
                {
                    errorProvider1.SetError(txtCurrentPassword, "Current password is incorrect.");
                    isValid = false;
                }
            }

            // New password
            if (txtNewPassword.Text.Length < 4)
            {
                errorProvider1.SetError(txtNewPassword, "New password must be at least 4 characters.");
                isValid = false;
            }
            else if (txtNewPassword.Text == txtCurrentPassword.Text)
            {
                errorProvider1.SetError(txtNewPassword, "New password must be different from the current one.");
                isValid = false;
            }

            // Confirmation
            if (txtConfirmPassword.Text != txtNewPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "Passwords do not match.");
                isValid = false;
            }

            return isValid;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            bool inputIsValid = _ValidateInput();

            if (inputIsValid == false)
            {
                return;
            }

            bool isChanged = UserServices.ChangePassword(_UserID, txtCurrentPassword.Text, txtNewPassword.Text);

            if (isChanged)
            {
                MessageBox.Show("Password changed successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to change the password.", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
