namespace FunFestival_Desktop_App
{
    partial class AddProduct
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
            button1 = new Button();
            tbProductName = new TextBox();
            tbPrice = new TextBox();
            tbQuantity = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblVat = new Label();
            tbVat = new TextBox();
            rbWithVat = new RadioButton();
            lblCategory = new Label();
            cbCategory = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(98, 305);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(101, 27);
            button1.TabIndex = 0;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tbProductName
            // 
            tbProductName.Location = new Point(151, 18);
            tbProductName.Margin = new Padding(2);
            tbProductName.Name = "tbProductName";
            tbProductName.Size = new Size(136, 27);
            tbProductName.TabIndex = 1;
            // 
            // tbPrice
            // 
            tbPrice.Location = new Point(151, 73);
            tbPrice.Margin = new Padding(2);
            tbPrice.Name = "tbPrice";
            tbPrice.Size = new Size(136, 27);
            tbPrice.TabIndex = 2;
            // 
            // tbQuantity
            // 
            tbQuantity.Location = new Point(151, 131);
            tbQuantity.Margin = new Padding(2);
            tbQuantity.Name = "tbQuantity";
            tbQuantity.Size = new Size(136, 27);
            tbQuantity.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 21);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 4;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 76);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 5;
            label2.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 134);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 6;
            label3.Text = "Quantity";
            // 
            // lblVat
            // 
            lblVat.AutoSize = true;
            lblVat.Location = new Point(33, 238);
            lblVat.Name = "lblVat";
            lblVat.Size = new Size(37, 20);
            lblVat.TabIndex = 8;
            lblVat.Text = "Vat:";
            // 
            // tbVat
            // 
            tbVat.Location = new Point(151, 235);
            tbVat.Margin = new Padding(2);
            tbVat.Name = "tbVat";
            tbVat.Size = new Size(136, 27);
            tbVat.TabIndex = 7;
            // 
            // rbWithVat
            // 
            rbWithVat.AutoSize = true;
            rbWithVat.Location = new Point(160, 267);
            rbWithVat.Name = "rbWithVat";
            rbWithVat.Size = new Size(127, 24);
            rbWithVat.TabIndex = 9;
            rbWithVat.TabStop = true;
            rbWithVat.Text = "VAT Included";
            rbWithVat.UseVisualStyleBackColor = true;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(33, 186);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(76, 20);
            lblCategory.TabIndex = 10;
            lblCategory.Text = "Category";
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "Food", "Drink", "Electronic" });
            cbCategory.Location = new Point(151, 183);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(136, 28);
            cbCategory.TabIndex = 11;
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 360);
            Controls.Add(cbCategory);
            Controls.Add(lblCategory);
            Controls.Add(rbWithVat);
            Controls.Add(lblVat);
            Controls.Add(tbVat);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbQuantity);
            Controls.Add(tbPrice);
            Controls.Add(tbProductName);
            Controls.Add(button1);
            Margin = new Padding(2);
            Name = "AddProduct";
            Text = "AddProduct";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox tbProductName;
        private TextBox tbPrice;
        private TextBox tbQuantity;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblVat;
        private TextBox tbVat;
        private RadioButton rbWithVat;
        private Label lblCategory;
        private ComboBox cbCategory;
    }
}