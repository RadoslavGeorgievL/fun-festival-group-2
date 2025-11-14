namespace FunFestival_Desktop_App
{
    partial class LocationForm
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
            gbLocationInfo = new GroupBox();
            lblAddress = new Label();
            tbAddress = new TextBox();
            btnUpdate = new Button();
            btnCreate = new Button();
            lblRent = new Label();
            gbResult = new GroupBox();
            lsbLocations = new ListBox();
            nudRent = new NumericUpDown();
            gbLocationInfo.SuspendLayout();
            gbResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRent).BeginInit();
            SuspendLayout();
            // 
            // gbLocationInfo
            // 
            gbLocationInfo.Controls.Add(nudRent);
            gbLocationInfo.Controls.Add(lblAddress);
            gbLocationInfo.Controls.Add(tbAddress);
            gbLocationInfo.Controls.Add(btnUpdate);
            gbLocationInfo.Controls.Add(btnCreate);
            gbLocationInfo.Controls.Add(lblRent);
            gbLocationInfo.Font = new Font("Microsoft YaHei UI", 14F);
            gbLocationInfo.Location = new Point(589, 14);
            gbLocationInfo.Margin = new Padding(4);
            gbLocationInfo.Name = "gbLocationInfo";
            gbLocationInfo.Padding = new Padding(4);
            gbLocationInfo.Size = new Size(563, 691);
            gbLocationInfo.TabIndex = 12;
            gbLocationInfo.TabStop = false;
            gbLocationInfo.Text = "Location Info:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(16, 73);
            lblAddress.Margin = new Padding(4, 0, 4, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(106, 31);
            lblAddress.TabIndex = 14;
            lblAddress.Text = "Address";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(130, 70);
            tbAddress.Margin = new Padding(4);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(425, 37);
            tbAddress.TabIndex = 13;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(312, 572);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(243, 100);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(8, 572);
            btnCreate.Margin = new Padding(4);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(243, 100);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // lblRent
            // 
            lblRent.AutoSize = true;
            lblRent.Location = new Point(16, 173);
            lblRent.Margin = new Padding(4, 0, 4, 0);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(68, 31);
            lblRent.TabIndex = 7;
            lblRent.Text = "Rent";
            // 
            // gbResult
            // 
            gbResult.Controls.Add(lsbLocations);
            gbResult.Font = new Font("Microsoft YaHei UI", 14F);
            gbResult.Location = new Point(18, 14);
            gbResult.Margin = new Padding(4);
            gbResult.Name = "gbResult";
            gbResult.Padding = new Padding(4);
            gbResult.Size = new Size(563, 691);
            gbResult.TabIndex = 13;
            gbResult.TabStop = false;
            gbResult.Text = "Result:";
            // 
            // lsbLocations
            // 
            lsbLocations.FormattingEnabled = true;
            lsbLocations.ItemHeight = 30;
            lsbLocations.Location = new Point(8, 55);
            lsbLocations.Margin = new Padding(4);
            lsbLocations.Name = "lsbLocations";
            lsbLocations.Size = new Size(547, 604);
            lsbLocations.TabIndex = 6;
            lsbLocations.SelectedIndexChanged += lsbLocations_SelectedIndexChanged;
            // 
            // nudRent
            // 
            nudRent.DecimalPlaces = 2;
            nudRent.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudRent.Location = new Point(130, 167);
            nudRent.Name = "nudRent";
            nudRent.Size = new Size(425, 37);
            nudRent.TabIndex = 17;
            // 
            // LocationForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 719);
            Controls.Add(gbResult);
            Controls.Add(gbLocationInfo);
            Margin = new Padding(4);
            Name = "LocationForm";
            Text = "LocationForm";
            gbLocationInfo.ResumeLayout(false);
            gbLocationInfo.PerformLayout();
            gbResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudRent).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbLocationInfo;
        private Label lblAddress;
        private TextBox tbAddress;
        private Button btnUpdate;
        private Button btnCreate;
        private Label lblRent;
        private GroupBox gbResult;
        private ListBox lsbLocations;
        private NumericUpDown nudRent;
    }
}