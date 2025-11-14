namespace FunFestival_Desktop_App
{
    partial class TicketsForm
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
            tcTicket = new TabControl();
            tpSearchAndBuy = new TabPage();
            gbSearch = new GroupBox();
            btnReScan = new Button();
            pictureBoxCamera = new PictureBox();
            lblSB = new Label();
            tbID = new TextBox();
            tpExecuteTicket = new TabPage();
            btnBack = new Button();
            lblStatue = new Label();
            btnUsed = new Button();
            btnSuspend = new Button();
            lblPrice = new Label();
            lblTicketID = new Label();
            lblUserID = new Label();
            tcTicket.SuspendLayout();
            tpSearchAndBuy.SuspendLayout();
            gbSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCamera).BeginInit();
            tpExecuteTicket.SuspendLayout();
            SuspendLayout();
            // 
            // tcTicket
            // 
            tcTicket.Controls.Add(tpSearchAndBuy);
            tcTicket.Controls.Add(tpExecuteTicket);
            tcTicket.Location = new Point(3, 0);
            tcTicket.Name = "tcTicket";
            tcTicket.SelectedIndex = 0;
            tcTicket.Size = new Size(905, 537);
            tcTicket.TabIndex = 18;
            // 
            // tpSearchAndBuy
            // 
            tpSearchAndBuy.BackgroundImageLayout = ImageLayout.Stretch;
            tpSearchAndBuy.Controls.Add(gbSearch);
            tpSearchAndBuy.Location = new Point(4, 24);
            tpSearchAndBuy.Name = "tpSearchAndBuy";
            tpSearchAndBuy.Padding = new Padding(3, 3, 3, 3);
            tpSearchAndBuy.Size = new Size(897, 509);
            tpSearchAndBuy.TabIndex = 0;
            tpSearchAndBuy.Text = "Search&Pay";
            tpSearchAndBuy.UseVisualStyleBackColor = true;
            // 
            // gbSearch
            // 
            gbSearch.Controls.Add(btnReScan);
            gbSearch.Controls.Add(pictureBoxCamera);
            gbSearch.Controls.Add(lblSB);
            gbSearch.Controls.Add(tbID);
            gbSearch.Font = new Font("Microsoft YaHei UI", 12F);
            gbSearch.Location = new Point(7, 3);
            gbSearch.Name = "gbSearch";
            gbSearch.Size = new Size(885, 462);
            gbSearch.TabIndex = 8;
            gbSearch.TabStop = false;
            gbSearch.Text = "Search";
            // 
            // btnReScan
            // 
            btnReScan.Location = new Point(748, 398);
            btnReScan.Margin = new Padding(2);
            btnReScan.Name = "btnReScan";
            btnReScan.Size = new Size(131, 59);
            btnReScan.TabIndex = 21;
            btnReScan.Text = "Re-Scan";
            btnReScan.UseVisualStyleBackColor = true;
            btnReScan.Click += btnReScan_Click;
            // 
            // pictureBoxCamera
            // 
            pictureBoxCamera.Location = new Point(5, 64);
            pictureBoxCamera.Margin = new Padding(2, 2, 2, 2);
            pictureBoxCamera.Name = "pictureBoxCamera";
            pictureBoxCamera.Size = new Size(874, 393);
            pictureBoxCamera.TabIndex = 18;
            pictureBoxCamera.TabStop = false;
            // 
            // lblSB
            // 
            lblSB.AutoSize = true;
            lblSB.Location = new Point(0, 27);
            lblSB.Name = "lblSB";
            lblSB.Size = new Size(88, 21);
            lblSB.TabIndex = 17;
            lblSB.Text = "Search by:";
            // 
            // tbID
            // 
            tbID.Location = new Point(93, 21);
            tbID.Name = "tbID";
            tbID.Size = new Size(787, 28);
            tbID.TabIndex = 6;
            // 
            // tpExecuteTicket
            // 
            tpExecuteTicket.BackgroundImageLayout = ImageLayout.Stretch;
            tpExecuteTicket.Controls.Add(btnBack);
            tpExecuteTicket.Controls.Add(lblStatue);
            tpExecuteTicket.Controls.Add(btnUsed);
            tpExecuteTicket.Controls.Add(btnSuspend);
            tpExecuteTicket.Controls.Add(lblPrice);
            tpExecuteTicket.Controls.Add(lblTicketID);
            tpExecuteTicket.Controls.Add(lblUserID);
            tpExecuteTicket.ForeColor = SystemColors.ActiveCaptionText;
            tpExecuteTicket.Location = new Point(4, 24);
            tpExecuteTicket.Name = "tpExecuteTicket";
            tpExecuteTicket.Padding = new Padding(3, 3, 3, 3);
            tpExecuteTicket.Size = new Size(897, 509);
            tpExecuteTicket.TabIndex = 1;
            tpExecuteTicket.Text = "Execute Ticket";
            tpExecuteTicket.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(726, 320);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(151, 74);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblStatue
            // 
            lblStatue.AutoSize = true;
            lblStatue.Font = new Font("Microsoft YaHei UI", 12F);
            lblStatue.Location = new Point(17, 226);
            lblStatue.Name = "lblStatue";
            lblStatue.Size = new Size(63, 21);
            lblStatue.TabIndex = 5;
            lblStatue.Text = "Statue:";
            // 
            // btnUsed
            // 
            btnUsed.Location = new Point(383, 319);
            btnUsed.Name = "btnUsed";
            btnUsed.Size = new Size(151, 74);
            btnUsed.TabIndex = 4;
            btnUsed.Text = "Check Out";
            btnUsed.UseVisualStyleBackColor = true;
            btnUsed.Click += btnUsed_Click;
            // 
            // btnSuspend
            // 
            btnSuspend.Location = new Point(17, 320);
            btnSuspend.Name = "btnSuspend";
            btnSuspend.Size = new Size(151, 74);
            btnSuspend.TabIndex = 3;
            btnSuspend.Text = "Suspend";
            btnSuspend.UseVisualStyleBackColor = true;
            btnSuspend.Click += btnSuspend_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Microsoft YaHei UI", 12F);
            lblPrice.Location = new Point(17, 152);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(51, 21);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price:";
            // 
            // lblTicketID
            // 
            lblTicketID.AutoSize = true;
            lblTicketID.Font = new Font("Microsoft YaHei UI", 12F);
            lblTicketID.Location = new Point(17, 83);
            lblTicketID.Name = "lblTicketID";
            lblTicketID.Size = new Size(81, 21);
            lblTicketID.TabIndex = 1;
            lblTicketID.Text = "Ticket ID:";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Microsoft YaHei UI", 12F);
            lblUserID.Location = new Point(17, 22);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(70, 21);
            lblUserID.TabIndex = 0;
            lblUserID.Text = "User ID:";
            // 
            // TicketsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(909, 539);
            Controls.Add(tcTicket);
            Name = "TicketsForm";
            Text = "Ticket";
            FormClosing += TicketsForm_FormClosing;
            Load += TicketsForm_Load;
            tcTicket.ResumeLayout(false);
            tpSearchAndBuy.ResumeLayout(false);
            gbSearch.ResumeLayout(false);
            gbSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCamera).EndInit();
            tpExecuteTicket.ResumeLayout(false);
            tpExecuteTicket.PerformLayout();
            ResumeLayout(false);
        }
        #endregion
        private Label lblSBTI;
        private TextBox tbSearchTicketByID;
        private Label lblSBUI;
        private TabControl tcTicket;
        private TabPage tpSearchAndBuy;
        private GroupBox gbSearch;
        private Label lblSB;
        private RadioButton rbByUserID;
        private RadioButton rbByTicketID;
        private TextBox tbID;
        private TabPage tpExecuteTicket;
        private Label lblPrice;
        private Label lblTicketID;
        private Label lblUserID;
        private Button btnBack;
        private Label lblStatue;
        private Button btnUsed;
        private Button btnSuspend;
        private Button btnback2;
        private PictureBox pictureBoxCamera;
        private Button btnReScan;
    }
}