using System;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
	public partial class frmPurchaseDiscountedItem : Form
	{
		private DiscountedItem?  discountedItem;

		public frmPurchaseDiscountedItem()
		{
			InitializeComponent();
			btnCompute.Click += btnCompute_Click;  
			btnSubmit.Click += btnSubmit_Click;
			logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
			exitApplicationToolStripMenuItem.Click += exitApplicationToolStripMenuItem_Click;
		}
		

		private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmLoginAccount loginForm = new frmLoginAccount();
			loginForm.Show();
			this.Close();
		}

		private void btnCompute_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtItem.Text) ||
					string.IsNullOrWhiteSpace(txtPrice.Text) ||
					string.IsNullOrWhiteSpace(txtQuantity.Text) ||
					string.IsNullOrWhiteSpace(txtDiscount.Text))
				{
					MessageBox.Show("Please fill in all fields.", "Notice",
									MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string name = txtItem.Text;
				double price = Convert.ToDouble(txtPrice.Text);
				int quantity = Convert.ToInt32(txtQuantity.Text);
				double discount = Convert.ToDouble(txtDiscount.Text);

				discountedItem = new DiscountedItem(name, price, quantity, discount);
				double total = discountedItem.getTotalPrice();
				lblTotalAmount.Text = total.ToString("F2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		
			private void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				if (discountedItem == null)
				{
					MessageBox.Show("Please click Compute first.", "Notice",
									MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(txtPayment.Text))
				{
					MessageBox.Show("Please enter the payment amount.", "Notice",
									MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				double payment = Convert.ToDouble(txtPayment.Text);

				double total = discountedItem.getTotalPrice();
				if (payment < total)
				{
					MessageBox.Show("Payment is less than the total amount.", "Notice",
									MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				discountedItem.setPayment(payment);
				double change = discountedItem.getChange();
				lblChange.Text = change.ToString("F2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}
		
	}
}