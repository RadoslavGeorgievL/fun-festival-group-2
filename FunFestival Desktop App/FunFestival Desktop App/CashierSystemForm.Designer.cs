namespace FunFestival_Desktop_App
{
    partial class CashierSystemForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbCheckOut = new TabPage();
            btnReScan = new Button();
            pictureBoxCamera = new PictureBox();
            label13 = new Label();
            tbWalletID = new TextBox();
            button2 = new Button();
            label12 = new Label();
            cmBxPayMeth = new ComboBox();
            label11 = new Label();
            tabPage1 = new TabPage();
            panel1 = new Panel();
            numUpDownSel = new NumericUpDown();
            addSelPrCartBtn = new Button();
            label6 = new Label();
            label5 = new Label();
            lsBxResultsSel = new ListBox();
            label4 = new Label();
            label3 = new Label();
            txtBxSearchPr = new TextBox();
            label2 = new Label();
            label1 = new Label();
            cmBxCategory = new ComboBox();
            tbPrSelection = new TabControl();
            panel2 = new Panel();
            numUpDownCart = new NumericUpDown();
            btnGoToChOt = new Button();
            rmPrCartBtn = new Button();
            label10 = new Label();
            label9 = new Label();
            chLsBxCart = new CheckedListBox();
            label8 = new Label();
            label7 = new Label();
            tbCheckOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCamera).BeginInit();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownSel).BeginInit();
            tbPrSelection.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownCart).BeginInit();
            SuspendLayout();
            // 
            // tbCheckOut
            // 
            tbCheckOut.Controls.Add(btnReScan);
            tbCheckOut.Controls.Add(pictureBoxCamera);
            tbCheckOut.Controls.Add(label13);
            tbCheckOut.Controls.Add(tbWalletID);
            tbCheckOut.Controls.Add(button2);
            tbCheckOut.Controls.Add(label12);
            tbCheckOut.Controls.Add(cmBxPayMeth);
            tbCheckOut.Controls.Add(label11);
            tbCheckOut.Location = new Point(4, 26);
            tbCheckOut.Margin = new Padding(2);
            tbCheckOut.Name = "tbCheckOut";
            tbCheckOut.Padding = new Padding(2);
            tbCheckOut.Size = new Size(558, 529);
            tbCheckOut.TabIndex = 2;
            tbCheckOut.Text = "Checkout";
            tbCheckOut.UseVisualStyleBackColor = true;
            // 
            // btnReScan
            // 
            btnReScan.Location = new Point(425, 458);
            btnReScan.Margin = new Padding(2);
            btnReScan.Name = "btnReScan";
            btnReScan.Size = new Size(131, 67);
            btnReScan.TabIndex = 20;
            btnReScan.Text = "Re-Scan";
            btnReScan.UseVisualStyleBackColor = true;
            btnReScan.Click += btnReScan_Click;
            // 
            // pictureBoxCamera
            // 
            pictureBoxCamera.Location = new Point(5, 107);
            pictureBoxCamera.Margin = new Padding(2, 3, 2, 3);
            pictureBoxCamera.Name = "pictureBoxCamera";
            pictureBoxCamera.Size = new Size(551, 336);
            pictureBoxCamera.TabIndex = 19;
            pictureBoxCamera.TabStop = false;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(219, 60);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(64, 17);
            label13.TabIndex = 5;
            label13.Text = "Wallet ID:";
            // 
            // tbWalletID
            // 
            tbWalletID.Location = new Point(5, 80);
            tbWalletID.Margin = new Padding(2);
            tbWalletID.Name = "tbWalletID";
            tbWalletID.Size = new Size(552, 23);
            tbWalletID.TabIndex = 4;
            // 
            // button2
            // 
            button2.Location = new Point(5, 458);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(131, 67);
            button2.TabIndex = 3;
            button2.Text = "Pay";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(12, 11);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(95, 17);
            label12.TabIndex = 2;
            label12.Text = "Staff Member: ";
            // 
            // cmBxPayMeth
            // 
            cmBxPayMeth.FormattingEnabled = true;
            cmBxPayMeth.Location = new Point(128, 35);
            cmBxPayMeth.Margin = new Padding(2);
            cmBxPayMeth.Name = "cmBxPayMeth";
            cmBxPayMeth.Size = new Size(188, 25);
            cmBxPayMeth.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(12, 37);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(108, 17);
            label11.TabIndex = 0;
            label11.Text = "Payment options:";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Margin = new Padding(2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2);
            tabPage1.Size = new Size(558, 529);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Product Selection";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(numUpDownSel);
            panel1.Controls.Add(addSelPrCartBtn);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lsBxResultsSel);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtBxSearchPr);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmBxCategory);
            panel1.Location = new Point(3, 3);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(552, 525);
            panel1.TabIndex = 2;
            // 
            // numUpDownSel
            // 
            numUpDownSel.Location = new Point(321, 340);
            numUpDownSel.Margin = new Padding(2);
            numUpDownSel.Name = "numUpDownSel";
            numUpDownSel.Size = new Size(67, 23);
            numUpDownSel.TabIndex = 9;
            // 
            // addSelPrCartBtn
            // 
            addSelPrCartBtn.Location = new Point(321, 401);
            addSelPrCartBtn.Margin = new Padding(2);
            addSelPrCartBtn.Name = "addSelPrCartBtn";
            addSelPrCartBtn.Size = new Size(184, 38);
            addSelPrCartBtn.TabIndex = 2;
            addSelPrCartBtn.Text = "Add selected product to cart";
            addSelPrCartBtn.UseVisualStyleBackColor = true;
            addSelPrCartBtn.Click += addSelPrCartBtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(321, 249);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(114, 17);
            label6.TabIndex = 8;
            label6.Text = "Selected product: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(51, 220);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(49, 17);
            label5.TabIndex = 7;
            label5.Text = "Results";
            // 
            // lsBxResultsSel
            // 
            lsBxResultsSel.FormattingEnabled = true;
            lsBxResultsSel.ItemHeight = 17;
            lsBxResultsSel.Location = new Point(51, 249);
            lsBxResultsSel.Margin = new Padding(2);
            lsBxResultsSel.Name = "lsBxResultsSel";
            lsBxResultsSel.Size = new Size(230, 191);
            lsBxResultsSel.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(321, 315);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 5;
            label4.Text = "Quantity";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 494);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(532, 17);
            label3.TabIndex = 4;
            label3.Text = "NOTE: Searching products can be combined with the category section for accurate results";
            // 
            // txtBxSearchPr
            // 
            txtBxSearchPr.Location = new Point(182, 104);
            txtBxSearchPr.Margin = new Padding(2);
            txtBxSearchPr.Name = "txtBxSearchPr";
            txtBxSearchPr.Size = new Size(186, 23);
            txtBxSearchPr.TabIndex = 3;
            txtBxSearchPr.TextChanged += txtBxSearchPr_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(182, 66);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(106, 17);
            label2.TabIndex = 2;
            label2.Text = "Search products:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(182, 140);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(134, 17);
            label1.TabIndex = 0;
            label1.Text = "Products by Category";
            // 
            // cmBxCategory
            // 
            cmBxCategory.FormattingEnabled = true;
            cmBxCategory.Location = new Point(182, 172);
            cmBxCategory.Margin = new Padding(2);
            cmBxCategory.Name = "cmBxCategory";
            cmBxCategory.Size = new Size(186, 25);
            cmBxCategory.TabIndex = 1;
            cmBxCategory.SelectedIndexChanged += cmBxCategory_SelectedIndexChanged;
            // 
            // tbPrSelection
            // 
            tbPrSelection.Controls.Add(tabPage1);
            tbPrSelection.Controls.Add(tbCheckOut);
            tbPrSelection.Location = new Point(1, 0);
            tbPrSelection.Margin = new Padding(2);
            tbPrSelection.Name = "tbPrSelection";
            tbPrSelection.SelectedIndex = 0;
            tbPrSelection.Size = new Size(566, 559);
            tbPrSelection.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(numUpDownCart);
            panel2.Controls.Add(btnGoToChOt);
            panel2.Controls.Add(rmPrCartBtn);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(chLsBxCart);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(569, 25);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(334, 535);
            panel2.TabIndex = 1;
            // 
            // numUpDownCart
            // 
            numUpDownCart.Location = new Point(50, 314);
            numUpDownCart.Margin = new Padding(2);
            numUpDownCart.Name = "numUpDownCart";
            numUpDownCart.Size = new Size(67, 23);
            numUpDownCart.TabIndex = 10;
            numUpDownCart.ValueChanged += numUpDownCart_ValueChanged;
            // 
            // btnGoToChOt
            // 
            btnGoToChOt.Location = new Point(107, 458);
            btnGoToChOt.Margin = new Padding(2);
            btnGoToChOt.Name = "btnGoToChOt";
            btnGoToChOt.Size = new Size(114, 45);
            btnGoToChOt.TabIndex = 2;
            btnGoToChOt.Text = "Checkout";
            btnGoToChOt.UseVisualStyleBackColor = true;
            btnGoToChOt.Click += btnGoToChOt_Click;
            // 
            // rmPrCartBtn
            // 
            rmPrCartBtn.Location = new Point(190, 296);
            rmPrCartBtn.Margin = new Padding(2);
            rmPrCartBtn.Name = "rmPrCartBtn";
            rmPrCartBtn.Size = new Size(107, 42);
            rmPrCartBtn.TabIndex = 2;
            rmPrCartBtn.Text = "Remove Product from Cart";
            rmPrCartBtn.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(50, 80);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(110, 17);
            label10.TabIndex = 6;
            label10.Text = "Selected product:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(50, 286);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(56, 17);
            label9.TabIndex = 5;
            label9.Text = "Quantity";
            // 
            // chLsBxCart
            // 
            chLsBxCart.FormattingEnabled = true;
            chLsBxCart.Location = new Point(50, 107);
            chLsBxCart.Margin = new Padding(2);
            chLsBxCart.Name = "chLsBxCart";
            chLsBxCart.Size = new Size(248, 148);
            chLsBxCart.TabIndex = 3;
            chLsBxCart.SelectedIndexChanged += chLsBxCart_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(50, 47);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(101, 17);
            label8.TabIndex = 2;
            label8.Text = "Products in Cart";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(50, 17);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(32, 17);
            label7.TabIndex = 2;
            label7.Text = "Cart";
            // 
            // CashierSystemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(909, 560);
            Controls.Add(panel2);
            Controls.Add(tbPrSelection);
            Margin = new Padding(2);
            Name = "CashierSystemForm";
            Text = "CashierSystemForm";
            Load += CashierSystemForm_Load;
            tbCheckOut.ResumeLayout(false);
            tbCheckOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCamera).EndInit();
            tabPage1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownSel).EndInit();
            tbPrSelection.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownCart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabPage tbCheckOut;
        private TabPage tabPage1;
        private Panel panel1;
        private Label label6;
        private Label label5;
        private ListBox lsBxResultsSel;
        private Label label4;
        private Label label3;
        private TextBox txtBxSearchPr;
        private Label label2;
        private Label label1;
        private ComboBox cmBxCategory;
        private TabControl tbPrSelection;
        private Panel panel2;
        private Label label7;
        private CheckedListBox chLsBxCart;
        private Label label8;
        private Label label10;
        private Label label9;
        private Button rmPrCartBtn;
        private Button btnGoToChOt;
        private Button addSelPrCartBtn;
        private Label label11;
        private ComboBox cmBxPayMeth;
        private Label label12;
        private Button button2;
        private NumericUpDown numUpDownSel;
        private NumericUpDown numUpDownCart;
        private TextBox tbWalletID;
        private Label label13;
        private PictureBox pictureBoxCamera;
        private Button btnReScan;
    }
}
