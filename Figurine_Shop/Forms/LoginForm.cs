using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Figurine_Shop.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void lblChoose_Click(object sender, EventArgs e)
        {

        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            var userForm = new UserForm();
            userForm.Show();

            
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (txtAdminPassword.Text == Settings.AdminPassword)
            {
                
                var adminForm = new AdminForm();
                adminForm.Show();
                this.Hide();
            }
            else
            {
                
                lblError.Text = "Неверный пароль";
                txtAdminPassword.Clear();
            }

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
