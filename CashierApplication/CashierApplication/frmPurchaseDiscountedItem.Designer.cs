namespace CashierApplication
{
    partial class frmPurchaseDiscountedItem
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtItem = new TextBox();
            label2 = new Label();
            txtPrice = new TextBox();
            txtDiscount = new TextBox();
            label3 = new Label();
            txtQuantity = new TextBox();
            btnCompute = new Button();
            label4 = new Label();
            label5 = new Label();
            txtPayment = new TextBox();
            btnSubmit = new Button();
            label6 = new Label();
            label7 = new Label();
            lblTotalAmount = new Label();
            lblChange = new Label();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            exitApplicationToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 32);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "Item:";
            // 
            // txtItem
            // 
            txtItem.Location = new Point(25, 50);
            txtItem.Name = "txtItem";
            txtItem.Size = new Size(99, 23);
            txtItem.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(203, 88);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 0;
            label2.Text = "Quantity:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(25, 106);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(99, 23);
            txtPrice.TabIndex = 1;
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(203, 50);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(99, 23);
            txtDiscount.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(203, 32);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 0;
            label3.Text = "Discount(%):";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(203, 106);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(99, 23);
            txtQuantity.TabIndex = 1;
            // 
            // btnCompute
            // 
            btnCompute.Location = new Point(107, 141);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(112, 25);
            btnCompute.TabIndex = 2;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 88);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 0;
            label4.Text = "Price:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1, 206);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 0;
            label5.Text = "Payment Received:";
            // 
            // txtPayment
            // 
            txtPayment.Location = new Point(114, 203);
            txtPayment.Name = "txtPayment";
            txtPayment.Size = new Size(99, 23);
            txtPayment.TabIndex = 1;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(246, 198);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(72, 31);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 174);
            label6.Name = "label6";
            label6.Size = new Size(83, 15);
            label6.TabIndex = 4;
            label6.Text = "Total Amount:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(25, 248);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 5;
            label7.Text = "Change:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(107, 174);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(38, 15);
            lblTotalAmount.TabIndex = 6;
            lblTotalAmount.Text = "label8";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(86, 248);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(38, 15);
            lblChange.TabIndex = 7;
            lblChange.Text = "label9";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(349, 24);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutToolStripMenuItem, exitApplicationToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(180, 22);
            logoutToolStripMenuItem.Text = "Logout";
            // 
            // exitApplicationToolStripMenuItem
            // 
            exitApplicationToolStripMenuItem.Name = "exitApplicationToolStripMenuItem";
            exitApplicationToolStripMenuItem.Size = new Size(180, 22);
            exitApplicationToolStripMenuItem.Text = "Exit Application";
            // 
            // frmPurchaseDiscountedItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(349, 288);
            Controls.Add(lblChange);
            Controls.Add(lblTotalAmount);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnSubmit);
            Controls.Add(btnCompute);
            Controls.Add(txtPayment);
            Controls.Add(txtPrice);
            Controls.Add(txtQuantity);
            Controls.Add(txtDiscount);
            Controls.Add(txtItem);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Name = "frmPurchaseDiscountedItem";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtItem;
        private Label label2;
        private TextBox txtPrice;
        private TextBox txtDiscount;
        private Label label3;
        private TextBox txtQuantity;
        private Button btnCompute;
        private Label label4;
        private Label label5;
        private TextBox txtPayment;
        private Button btnSubmit;
        private Label label6;
        private Label label7;
        private Label lblTotalAmount;
        private Label lblChange;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem exitApplicationToolStripMenuItem;
    }
}
