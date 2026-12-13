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
    public partial class User_Details : Form
    {
        private readonly int _UserID;
        public User_Details(int userID)
        {
            InitializeComponent();
            _UserID = userID;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void User_Details_Load(object sender, EventArgs e)
        {
            if (!ctrlUserCard1.LoadUserInfo(_UserID))
            {
                MessageBox.Show("This user no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}
