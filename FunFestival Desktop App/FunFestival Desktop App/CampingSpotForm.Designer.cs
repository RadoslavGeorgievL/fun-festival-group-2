namespace FunFestival_Desktop_App
{
    partial class CampingSpotForm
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
            tbRent = new TextBox();
            btnCreate = new Button();
            btnUpdate = new Button();
            Electricity = new CheckBox();
            lsbCampingSpot = new ListBox();
            lblRent = new Label();
            lblSize = new Label();
            tbSize = new TextBox();
            lblm2 = new Label();
            gbCampingSpotInfo = new GroupBox();
            lblName = new Label();
            tbName = new TextBox();
            cbLocations = new ComboBox();
            lblLocation = new Label();
            gbResult = new GroupBox();
            gbCampingSpotInfo.SuspendLayout();
            gbResult.SuspendLayout();
            SuspendLayout();
            // 
            // tbRent
            // 
            tbRent.Location = new Point(138, 165);
            tbRent.Margin = new Padding(3, 4, 3, 4);
            tbRent.Name = "tbRent";
            tbRent.Size = new Size(349, 37);
            tbRent.TabIndex = 0;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(8, 572);
            btnCreate.Margin = new Padding(3, 4, 3, 4);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(243, 100);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(313, 572);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(243, 100);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Visible = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Electricity
            // 
            Electricity.AutoSize = true;
            Electricity.Location = new Point(138, 417);
            Electricity.Margin = new Padding(3, 4, 3, 4);
            Electricity.Name = "Electricity";
            Electricity.Size = new Size(145, 35);
            Electricity.TabIndex = 5;
            Electricity.Text = "Electricity";
            Electricity.UseVisualStyleBackColor = true;
            // 
            // lsbCampingSpot
            // 
            lsbCampingSpot.FormattingEnabled = true;
            lsbCampingSpot.ItemHeight = 30;
            lsbCampingSpot.Location = new Point(8, 55);
            lsbCampingSpot.Margin = new Padding(3, 4, 3, 4);
            lsbCampingSpot.Name = "lsbCampingSpot";
            lsbCampingSpot.Size = new Size(546, 604);
            lsbCampingSpot.TabIndex = 6;
            lsbCampingSpot.SelectedIndexChanged += lsbCampingSpot_SelectedIndexChanged;
            // 
            // lblRent
            // 
            lblRent.AutoSize = true;
            lblRent.Location = new Point(55, 168);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(68, 31);
            lblRent.TabIndex = 7;
            lblRent.Text = "Rent";
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(55, 262);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(60, 31);
            lblSize.TabIndex = 8;
            lblSize.Text = "Size";
            // 
            // tbSize
            // 
            tbSize.Location = new Point(138, 259);
            tbSize.Margin = new Padding(3, 4, 3, 4);
            tbSize.Name = "tbSize";
            tbSize.Size = new Size(349, 37);
            tbSize.TabIndex = 9;
            // 
            // lblm2
            // 
            lblm2.AutoSize = true;
            lblm2.Location = new Point(501, 262);
            lblm2.Name = "lblm2";
            lblm2.Size = new Size(50, 31);
            lblm2.TabIndex = 10;
            lblm2.Text = "m2";
            // 
            // gbCampingSpotInfo
            // 
            gbCampingSpotInfo.Controls.Add(lblName);
            gbCampingSpotInfo.Controls.Add(tbName);
            gbCampingSpotInfo.Controls.Add(cbLocations);
            gbCampingSpotInfo.Controls.Add(lblLocation);
            gbCampingSpotInfo.Controls.Add(btnUpdate);
            gbCampingSpotInfo.Controls.Add(tbRent);
            gbCampingSpotInfo.Controls.Add(lblm2);
            gbCampingSpotInfo.Controls.Add(btnCreate);
            gbCampingSpotInfo.Controls.Add(tbSize);
            gbCampingSpotInfo.Controls.Add(Electricity);
            gbCampingSpotInfo.Controls.Add(lblSize);
            gbCampingSpotInfo.Controls.Add(lblRent);
            gbCampingSpotInfo.Font = new Font("Microsoft YaHei UI", 14F);
            gbCampingSpotInfo.Location = new Point(586, 14);
            gbCampingSpotInfo.Margin = new Padding(3, 4, 3, 4);
            gbCampingSpotInfo.Name = "gbCampingSpotInfo";
            gbCampingSpotInfo.Padding = new Padding(3, 4, 3, 4);
            gbCampingSpotInfo.Size = new Size(564, 691);
            gbCampingSpotInfo.TabIndex = 11;
            gbCampingSpotInfo.TabStop = false;
            gbCampingSpotInfo.Text = "Camping Spot Info:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(29, 356);
            lblName.Name = "lblName";
            lblName.Size = new Size(83, 31);
            lblName.TabIndex = 14;
            lblName.Text = "Name";
            // 
            // tbName
            // 
            tbName.Location = new Point(138, 353);
            tbName.Margin = new Padding(3, 4, 3, 4);
            tbName.Name = "tbName";
            tbName.Size = new Size(349, 37);
            tbName.TabIndex = 13;
            // 
            // cbLocations
            // 
            cbLocations.FormattingEnabled = true;
            cbLocations.Location = new Point(138, 71);
            cbLocations.Margin = new Padding(3, 4, 3, 4);
            cbLocations.Name = "cbLocations";
            cbLocations.Size = new Size(349, 38);
            cbLocations.TabIndex = 12;
            cbLocations.TextChanged += cbFestivals_TextChanged;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(7, 74);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(111, 31);
            lblLocation.TabIndex = 11;
            lblLocation.Text = "Location";
            // 
            // gbResult
            // 
            gbResult.Controls.Add(lsbCampingSpot);
            gbResult.Font = new Font("Microsoft YaHei UI", 14F);
            gbResult.Location = new Point(16, 14);
            gbResult.Margin = new Padding(3, 4, 3, 4);
            gbResult.Name = "gbResult";
            gbResult.Padding = new Padding(3, 4, 3, 4);
            gbResult.Size = new Size(564, 691);
            gbResult.TabIndex = 12;
            gbResult.TabStop = false;
            gbResult.Text = "Result:";
            // 
            // CampingSpotForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1168, 719);
            Controls.Add(gbResult);
            Controls.Add(gbCampingSpotInfo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CampingSpotForm";
            Text = "CampingSpot";
            gbCampingSpotInfo.ResumeLayout(false);
            gbCampingSpotInfo.PerformLayout();
            gbResult.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox tbRent;
        private Button btnCreate;
        private Button btnUpdate;
        private CheckBox Electricity;
        private ListBox lsbCampingSpot;
        private Label lblRent;
        private Label lblSize;
        private TextBox tbSize;
        private Label lblm2;
        private GroupBox gbCampingSpotInfo;
        private GroupBox gbResult;
        private ComboBox cbLocations;
        private Label lblLocation;
        private Label lblName;
        private TextBox tbName;
    }
}