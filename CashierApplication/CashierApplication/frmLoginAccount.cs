using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserAccountNamespace;

namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        private Cashier cashier = new Cashier("Lord Jerome Gonzalvo", "Finance", "cashier", "pass1234");

        public frmLoginAccount()
        {
            InitializeComponent();
        }

        private void frmLoginAccount_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
			if (string.IsNullOrWhiteSpace(txtUsername.Text) &&
		string.IsNullOrWhiteSpace(txtPassword.Text))
			{
				MessageBox.Show("Please enter your username and password.", "Validation Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUsername.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtUsername.Text))
			{
				MessageBox.Show("Please enter your username.", "Validation Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUsername.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtPassword.Text))
			{
				MessageBox.Show("Please enter your password.", "Validation Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtPassword.Focus();
				return;
			}

			string uName = txtUsername.Text.Trim();
			string password = txtPassword.Text;

			if (cashier.validateLogin(uName, password))
			{
				string welcomeMsg = "Welcome " + cashier.getFullName() +
									" of " + cashier.getDepartment();

				MessageBox.Show(welcomeMsg, "Login Successful",
								MessageBoxButtons.OK, MessageBoxIcon.Information);

				frmPurchaseDiscountedItem mainForm = new frmPurchaseDiscountedItem();
				mainForm.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("Invalid username or password. Please try again.", "Login Failed",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtPassword.Clear();
				txtPassword.Focus();
			}
		
	}
    }
}
