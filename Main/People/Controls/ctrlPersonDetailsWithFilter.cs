using BusinessLayer;
using Models;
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
    public partial class ctrlPersonDetailsWithFilter : UserControl
    {
        public event Action<int> PersonSelected;

        // The person currently shown, or -1 if none.
        public int PersonID { get; private set; } = -1;

        // Lock the search and Add Person when the person is fixed (e.g. editing an existing user).
        public bool FilterEnabled
        {
            get { return gbFilter.Enabled; }
            set { gbFilter.Enabled = value; }
        }
        public ctrlPersonDetailsWithFilter()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void ctrlPersonDetailsWithFilter_Load(object sender, EventArgs e)
        {
            cbFindBy.SelectedIndex = 0;
        }
        public void LoadPerson(int personID)
        {
            cbFindBy.SelectedIndex = 0;                 // "Person ID"
            txtFindValue.Text = personID.ToString();
            _Find();
        }

        private void _Find()
        {
            string text = txtFindValue.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show("Please enter a value to search.", "Missing Value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFindValue.Focus();
                return;
            }

            int personID = _ResolvePersonID(text);
            if (personID == -1 || !ctrlPersonDetails1.LoadPersonDetails(personID))
            {
                PersonID = -1;
                ctrlPersonDetails1.Reset();
                MessageBox.Show("No person found with this " + cbFindBy.Text + ".", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtFindValue.Focus();
                return;
            }

            PersonID = personID;
            PersonSelected?.Invoke(personID);
        }

        private int _ResolvePersonID(string text)
        {
            if (cbFindBy.Text == "Person ID")
                return int.TryParse(text, out int id) ? id : -1;

            PersonServices person = PersonServices.GetPersonByNationalNo(text);
            return person == null ? -1 : person.Person.PersonID;
        }
        private void txtFindValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _Find();
            }
        }

        private void txtFindValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFindBy.Text == "Person ID" && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _Find();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            int newPersonID;
            using (Add_Edit frm = new Add_Edit(-1))
            {
                frm.ShowDialog();
                newPersonID = frm.SavedPersonID;
            }

            if (newPersonID != -1)
                LoadPerson(newPersonID);
        }
        
    }
}
