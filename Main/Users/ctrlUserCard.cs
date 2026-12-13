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
    public partial class ctrlUserCard : UserControl
    {
        public ctrlUserCard()
        {
            InitializeComponent();
        }
        public bool LoadUserInfo(int userID)
        {
            UserServices service = UserServices.Find(userID);
            if (service == null)
            {
                Reset();
                return false;
            }

            lblUserID.Text = service.User.UserID.ToString();
            lblUserName.Text = service.User.UserName;
            lblIsActive.Text = service.User.IsActive ? "Yes" : "No";
            return ctrlPersonDetails1.LoadPersonDetails(service.User.PersonID);
        }

        public void Reset()
        {
            lblUserID.Text = lblUserName.Text = lblIsActive.Text = "???";
            ctrlPersonDetails1.Reset();
        }
    }
}
