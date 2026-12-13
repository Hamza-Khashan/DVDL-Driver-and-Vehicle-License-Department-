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
    public partial class Manage_Users : Form
    {
        public Manage_Users()
        {
            InitializeComponent();
        }
        private DataTable _UsersTable;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Manage_Users_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            cbIsActive.SelectedIndex = 0;
            _RefreshList();
        }
        private void _RefreshList()
        {
            _UsersTable = UserServices.GetAllUsers();
            dgvUsers.DataSource = _UsersTable;
            _ConfigureColumns();
            _ApplyFilter();
        }

        private void _ConfigureColumns()
        {
            if (dgvUsers.Columns.Count == 0)
                return;

            dgvUsers.Columns["UserID"].HeaderText = "User ID";
            dgvUsers.Columns["PersonID"].HeaderText = "Person ID";
            dgvUsers.Columns["FullName"].HeaderText = "Full Name";
            dgvUsers.Columns["UserName"].HeaderText = "User Name";
            dgvUsers.Columns["IsActive"].HeaderText = "Is Active";
        }

        // ---------- Filtering ----------

        private void _ApplyFilter()
        {
            if (_UsersTable == null)
                return;

            _UsersTable.DefaultView.RowFilter = _BuildFilter();
            lblRecordsCount.Text = "Records Count: " + dgvUsers.Rows.Count;
        }

        private string _BuildFilter()
        {
            string filterBy = cbFilterBy.Text;

            if (filterBy == "Is Active")
            {
                switch (cbIsActive.Text)
                {
                    case "Yes": return "IsActive = true";
                    case "No": return "IsActive = false";
                    default: return string.Empty;
                }
            }

            string text = txtFilterValue.Text.Trim();
            if (filterBy == "None" || text.Length == 0)
                return string.Empty;

            switch (filterBy)
            {
                case "User ID": return _ExactId("UserID", text);
                case "Person ID": return _ExactId("PersonID", text);
                case "User Name": return _Contains("UserName", text);
                case "Full Name": return _Contains("FullName", text);
            }
            return string.Empty;
        }

        // RowFilter that matches rows whose column contains the text, treating the text literally.
        private static string _Contains(string column, string text)
        {
            return $"Convert({column}, 'System.String') LIKE '%{_EscapeFilterValue(text)}%'";
        }

        // Escapes quotes (string literal) and LIKE wildcards.
        private static string _EscapeFilterValue(string text)
        {
            var sb = new StringBuilder();
            foreach (char c in text)
            {
                if (c == '\'')
                    sb.Append("''");
                else if (c == '[' || c == ']' || c == '*' || c == '%')
                    sb.Append('[').Append(c).Append(']');
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }
        // IDs are matched exactly (searching "1" must not return user 15).
        private static string _ExactId(string column, string text)
        {
            return int.TryParse(text, out int id) ? $"{column} = {id}" : $"{column} = -1";
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isActiveFilter = cbFilterBy.Text == "Is Active";

            txtFilterValue.Visible = cbFilterBy.SelectedIndex > 0 && !isActiveFilter;
            cbIsActive.Visible = isActiveFilter;
            txtFilterValue.Clear();
            cbIsActive.SelectedIndex = 0;
            _ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool idFilter = cbFilterBy.Text == "User ID" || cbFilterBy.Text == "Person ID";
            if (idFilter && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // ---------- Actions ----------

        private bool _TryGetSelectedUserID(out int userID)
        {
            userID = -1;
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            return true;
        }

        private void _ShowAddEdit(int userID)
        {
            using (Add_Edit_User frm = new Add_Edit_User(userID))
                frm.ShowDialog();
            _RefreshList();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            _ShowAddEdit(-1);
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowAddEdit(-1);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_TryGetSelectedUserID(out int userID))
                _ShowAddEdit(userID);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_TryGetSelectedUserID(out int userID))
                return;

            if (Session.CurrentUser != null && Session.CurrentUser.User.UserID == userID)
            {
                MessageBox.Show("You can't delete the account you are logged in with.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (UserServices.Delete(userID))
                MessageBox.Show("User deleted successfully.", "Delete Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Failed to delete the user because it is associated with other records. Set it to inactive instead.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            _RefreshList();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }

        private void ShowDetailsToolStripMenu_Click(object sender, EventArgs e)
        {
            if (!_TryGetSelectedUserID(out int userID))
                return;

            using (User_Details frm = new User_Details(userID))
                frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not implemented yet.", "Not Implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not implemented yet.", "Not Implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvUsers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvUsers.ClearSelection();
                dgvUsers.Rows[e.RowIndex].Selected = true;
            }
        }
    }
}
