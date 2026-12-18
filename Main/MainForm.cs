using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Main
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private Manage_People _PeopleForm;
        private Manage_Users _UsersForm;
        private void MainForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser != null)
            {
                this.Text = "DVLD - Logged in as " + Session.CurrentUser.User.UserName;
            }
        }

        private static void _ShowSingle<T>(ref T form, Form owner) where T : Form, new()
        {
            if (form == null || form.IsDisposed)
                form = new T();
            form.Show(owner);
            form.Activate();
        }
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSingle(ref _PeopleForm, this);
        }
        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSingle(ref _UsersForm, this);
        }
        public bool SignOutRequested { get; private set; }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to sign out?", "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                SignOutRequested = true;
                this.Close();
            }
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int currentUserID = Session.CurrentUser.User.UserID;

            using (Change_Password frm = new Change_Password(currentUserID))
            {
                frm.ShowDialog();
            }
        }

        private void userDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int currentUserID = Session.CurrentUser.User.UserID;

            using (User_Details frm = new User_Details(currentUserID))
            {
                frm.ShowDialog();
            }
        }
    }
}
