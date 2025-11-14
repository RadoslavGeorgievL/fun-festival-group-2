namespace FunFestival_Desktop_App
{
    partial class StandForm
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
            cmbstand = new ComboBox();
            tbRent = new TextBox();
            tbDeposit = new TextBox();
            lblRent = new Label();
            lblstandcategory = new Label();
            lbldeposit = new Label();
            btnCreate = new Button();
            lsbStand = new ListBox();
            tbName = new TextBox();
            label1 = new Label();
            btnUpdate = new Button();
            gbStandList = new GroupBox();
            gbStandEdit = new GroupBox();
            gbStandList.SuspendLayout();
            gbStandEdit.SuspendLayout();
            SuspendLayout();
            // 
            // cmbstand
            // 
            cmbstand.FormattingEnabled = true;
            cmbstand.Items.AddRange(new object[] { "Bar", "Food", "Souvenir", "Loaning" });
            cmbstand.Location = new Point(203, 171);
            cmbstand.Margin = new Padding(4);
            cmbstand.Name = "cmbstand";
            cmbstand.Size = new Size(369, 29);
            cmbstand.TabIndex = 0;
            // 
            // tbRent
            // 
            tbRent.Location = new Point(203, 101);
            tbRent.Margin = new Padding(4);
            tbRent.Name = "tbRent";
            tbRent.Size = new Size(369, 28);
            tbRent.TabIndex = 1;
            // 
            // tbDeposit
            // 
            tbDeposit.Location = new Point(203, 241);
            tbDeposit.Margin = new Padding(4);
            tbDeposit.Name = "tbDeposit";
            tbDeposit.Size = new Size(369, 28);
            tbDeposit.TabIndex = 2;
            // 
            // lblRent
            // 
            lblRent.AutoSize = true;
            lblRent.Location = new Point(23, 104);
            lblRent.Margin = new Padding(4, 0, 4, 0);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(49, 21);
            lblRent.TabIndex = 3;
            lblRent.Text = "Rent:";
            // 
            // lblstandcategory
            // 
            lblstandcategory.AutoSize = true;
            lblstandcategory.Location = new Point(23, 174);
            lblstandcategory.Margin = new Padding(4, 0, 4, 0);
            lblstandcategory.Name = "lblstandcategory";
            lblstandcategory.Size = new Size(132, 21);
            lblstandcategory.TabIndex = 4;
            lblstandcategory.Text = "Stand Category:";
            // 
            // lbldeposit
            // 
            lbldeposit.AutoSize = true;
            lbldeposit.Location = new Point(23, 244);
            lbldeposit.Margin = new Padding(4, 0, 4, 0);
            lbldeposit.Name = "lbldeposit";
            lbldeposit.Size = new Size(68, 21);
            lbldeposit.TabIndex = 5;
            lbldeposit.Text = "Deposit";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(385, 550);
            btnCreate.Margin = new Padding(4);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(187, 78);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // lsbStand
            // 
            lsbStand.FormattingEnabled = true;
            lsbStand.ItemHeight = 21;
            lsbStand.Location = new Point(7, 38);
            lsbStand.Margin = new Padding(4);
            lsbStand.Name = "lsbStand";
            lsbStand.Size = new Size(546, 571);
            lsbStand.TabIndex = 7;
            lsbStand.SelectedIndexChanged += lsbStand_SelectedIndexChanged;
            // 
            // tbName
            // 
            tbName.Location = new Point(203, 35);
            tbName.Margin = new Padding(4);
            tbName.Name = "tbName";
            tbName.Size = new Size(369, 28);
            tbName.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 38);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 10;
            label1.Text = "Name:";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(7, 550);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(187, 78);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Visible = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // gbStandList
            // 
            gbStandList.Controls.Add(lsbStand);
            gbStandList.Location = new Point(12, 12);
            gbStandList.Name = "gbStandList";
            gbStandList.Size = new Size(560, 635);
            gbStandList.TabIndex = 12;
            gbStandList.TabStop = false;
            gbStandList.Text = "Stand List:";
            // 
            // gbStandEdit
            // 
            gbStandEdit.Controls.Add(tbRent);
            gbStandEdit.Controls.Add(cmbstand);
            gbStandEdit.Controls.Add(btnUpdate);
            gbStandEdit.Controls.Add(tbDeposit);
            gbStandEdit.Controls.Add(label1);
            gbStandEdit.Controls.Add(lblRent);
            gbStandEdit.Controls.Add(tbName);
            gbStandEdit.Controls.Add(lblstandcategory);
            gbStandEdit.Controls.Add(btnCreate);
            gbStandEdit.Controls.Add(lbldeposit);
            gbStandEdit.Location = new Point(578, 12);
            gbStandEdit.Name = "gbStandEdit";
            gbStandEdit.Size = new Size(579, 635);
            gbStandEdit.TabIndex = 13;
            gbStandEdit.TabStop = false;
            gbStandEdit.Text = "Edit Stand:";
            // 
            // StandForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1207, 659);
            Controls.Add(gbStandEdit);
            Controls.Add(gbStandList);
            Font = new Font("Microsoft YaHei UI", 12F);
            Margin = new Padding(4);
            Name = "StandForm";
            Text = "StandForm";
            gbStandList.ResumeLayout(false);
            gbStandEdit.ResumeLayout(false);
            gbStandEdit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbstand;
        private TextBox tbRent;
        private TextBox tbDeposit;
        private Label lblRent;
        private Label lblstandcategory;
        private Label lbldeposit;
        private Button btnCreate;
        private ListBox lsbStand;
        private TextBox tbName;
        private Label label1;
        private Button btnUpdate;
        private GroupBox gbStandList;
        private GroupBox gbStandEdit;
    }
}