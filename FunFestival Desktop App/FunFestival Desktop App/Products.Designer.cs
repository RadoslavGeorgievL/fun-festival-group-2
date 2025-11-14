namespace FunFestival_Desktop_App
{
    partial class Products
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
            cbCategory = new ComboBox();
            lblCategory = new Label();
            rbWithVat = new RadioButton();
            lblVat = new Label();
            tbVat = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tbQuantity = new TextBox();
            tbPrice = new TextBox();
            tbProductName = new TextBox();
            btnAdd = new Button();
            bt_editpoduct = new Button();
            bt_dellite = new Button();
            lb_Products = new ListBox();
            gbProducts = new GroupBox();
            gbProductManagement = new GroupBox();
            gbProducts.SuspendLayout();
            gbProductManagement.SuspendLayout();
            SuspendLayout();
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "Food", "Drink", "Electronic" });
            cbCategory.Location = new Point(444, 243);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(168, 35);
            cbCategory.TabIndex = 23;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(339, 246);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(99, 27);
            lblCategory.TabIndex = 22;
            lblCategory.Text = "Category";
            // 
            // rbWithVat
            // 
            rbWithVat.AutoSize = true;
            rbWithVat.Location = new Point(154, 300);
            rbWithVat.Name = "rbWithVat";
            rbWithVat.Size = new Size(160, 31);
            rbWithVat.TabIndex = 21;
            rbWithVat.TabStop = true;
            rbWithVat.Text = "VAT Included";
            rbWithVat.UseVisualStyleBackColor = true;
            // 
            // lblVat
            // 
            lblVat.AutoSize = true;
            lblVat.Location = new Point(22, 246);
            lblVat.Name = "lblVat";
            lblVat.Size = new Size(49, 27);
            lblVat.TabIndex = 20;
            lblVat.Text = "Vat:";
            // 
            // tbVat
            // 
            tbVat.Location = new Point(115, 240);
            tbVat.Margin = new Padding(2);
            tbVat.Name = "tbVat";
            tbVat.Size = new Size(199, 33);
            tbVat.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 174);
            label3.Name = "label3";
            label3.Size = new Size(93, 27);
            label3.TabIndex = 18;
            label3.Text = "Quantity";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 104);
            label2.Name = "label2";
            label2.Size = new Size(58, 27);
            label2.TabIndex = 17;
            label2.Text = "Price";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 32);
            label1.Name = "label1";
            label1.Size = new Size(69, 27);
            label1.TabIndex = 16;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // tbQuantity
            // 
            tbQuantity.Location = new Point(115, 171);
            tbQuantity.Margin = new Padding(2);
            tbQuantity.Name = "tbQuantity";
            tbQuantity.Size = new Size(498, 33);
            tbQuantity.TabIndex = 15;
            // 
            // tbPrice
            // 
            tbPrice.Location = new Point(115, 101);
            tbPrice.Margin = new Padding(2);
            tbPrice.Name = "tbPrice";
            tbPrice.Size = new Size(498, 33);
            tbPrice.TabIndex = 14;
            // 
            // tbProductName
            // 
            tbProductName.Location = new Point(115, 31);
            tbProductName.Margin = new Padding(2);
            tbProductName.Name = "tbProductName";
            tbProductName.Size = new Size(498, 33);
            tbProductName.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(5, 615);
            btnAdd.Margin = new Padding(2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(173, 75);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // bt_editpoduct
            // 
            bt_editpoduct.Location = new Point(223, 615);
            bt_editpoduct.Margin = new Padding(2);
            bt_editpoduct.Name = "bt_editpoduct";
            bt_editpoduct.Size = new Size(173, 75);
            bt_editpoduct.TabIndex = 24;
            bt_editpoduct.Text = "Edit";
            bt_editpoduct.UseVisualStyleBackColor = true;
            bt_editpoduct.Visible = false;
            bt_editpoduct.Click += bt_editpoduct_Click;
            // 
            // bt_dellite
            // 
            bt_dellite.Location = new Point(440, 615);
            bt_dellite.Margin = new Padding(2);
            bt_dellite.Name = "bt_dellite";
            bt_dellite.Size = new Size(173, 75);
            bt_dellite.TabIndex = 25;
            bt_dellite.Text = "Delete";
            bt_dellite.UseVisualStyleBackColor = true;
            bt_dellite.Visible = false;
            bt_dellite.Click += bt_dellite_Click;
            // 
            // lb_Products
            // 
            lb_Products.FormattingEnabled = true;
            lb_Products.ItemHeight = 27;
            lb_Products.Location = new Point(6, 32);
            lb_Products.Name = "lb_Products";
            lb_Products.Size = new Size(503, 598);
            lb_Products.TabIndex = 12;
            lb_Products.SelectedIndexChanged += lb_Products_SelectedIndexChanged;
            // 
            // gbProducts
            // 
            gbProducts.Controls.Add(lb_Products);
            gbProducts.Font = new Font("Microsoft YaHei UI", 12F);
            gbProducts.Location = new Point(12, 12);
            gbProducts.Name = "gbProducts";
            gbProducts.Size = new Size(519, 695);
            gbProducts.TabIndex = 26;
            gbProducts.TabStop = false;
            gbProducts.Text = "Product list";
            // 
            // gbProductManagement
            // 
            gbProductManagement.Controls.Add(tbProductName);
            gbProductManagement.Controls.Add(btnAdd);
            gbProductManagement.Controls.Add(bt_dellite);
            gbProductManagement.Controls.Add(tbPrice);
            gbProductManagement.Controls.Add(bt_editpoduct);
            gbProductManagement.Controls.Add(tbQuantity);
            gbProductManagement.Controls.Add(cbCategory);
            gbProductManagement.Controls.Add(label1);
            gbProductManagement.Controls.Add(lblCategory);
            gbProductManagement.Controls.Add(label2);
            gbProductManagement.Controls.Add(rbWithVat);
            gbProductManagement.Controls.Add(label3);
            gbProductManagement.Controls.Add(lblVat);
            gbProductManagement.Controls.Add(tbVat);
            gbProductManagement.Font = new Font("Microsoft YaHei UI", 12F);
            gbProductManagement.Location = new Point(537, 12);
            gbProductManagement.Name = "gbProductManagement";
            gbProductManagement.Size = new Size(618, 695);
            gbProductManagement.TabIndex = 27;
            gbProductManagement.TabStop = false;
            gbProductManagement.Text = "Edit Product";
            // 
            // Products
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 719);
            Controls.Add(gbProductManagement);
            Controls.Add(gbProducts);
            Margin = new Padding(2);
            Name = "Products";
            Text = "Products";
            Load += Products_Load;
            gbProducts.ResumeLayout(false);
            gbProductManagement.ResumeLayout(false);
            gbProductManagement.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnAdd;
        private ComboBox cbCategory;
        private Label lblCategory;
        private RadioButton rbWithVat;
        private Label lblVat;
        private TextBox tbVat;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox tbQuantity;
        private TextBox tbPrice;
        private TextBox tbProductName;
        private Button bt_editpoduct;
        private Button bt_dellite;
        private ListBox lb_Products;
        private GroupBox gbProducts;
        private GroupBox gbProductManagement;
    }
}