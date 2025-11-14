namespace FunFestival_Desktop_App
{
    partial class TransactionsForm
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
            this.txtBxSearchQuery = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dtGrVwTransactions = new System.Windows.Forms.DataGridView();
            this.dtGrVwPurchaseLst = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbTransactionManagement = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtGrVwTransactions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGrVwPurchaseLst)).BeginInit();
            this.gbTransactionManagement.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBxSearchQuery
            // 
            this.txtBxSearchQuery.Location = new System.Drawing.Point(591, 319);
            this.txtBxSearchQuery.Margin = new System.Windows.Forms.Padding(2);
            this.txtBxSearchQuery.Name = "txtBxSearchQuery";
            this.txtBxSearchQuery.Size = new System.Drawing.Size(389, 37);
            this.txtBxSearchQuery.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(591, 224);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(421, 31);
            this.label7.TabIndex = 19;
            this.label7.Text = "Customer / Payment Transaction ID";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(713, 428);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(143, 71);
            this.btnSearch.TabIndex = 20;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dtGrVwTransactions
            // 
            this.dtGrVwTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGrVwTransactions.Location = new System.Drawing.Point(22, 80);
            this.dtGrVwTransactions.Margin = new System.Windows.Forms.Padding(2);
            this.dtGrVwTransactions.Name = "dtGrVwTransactions";
            this.dtGrVwTransactions.RowHeadersWidth = 82;
            this.dtGrVwTransactions.RowTemplate.Height = 41;
            this.dtGrVwTransactions.Size = new System.Drawing.Size(458, 253);
            this.dtGrVwTransactions.TabIndex = 21;
            // 
            // dtGrVwPurchaseLst
            // 
            this.dtGrVwPurchaseLst.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGrVwPurchaseLst.Location = new System.Drawing.Point(22, 416);
            this.dtGrVwPurchaseLst.Margin = new System.Windows.Forms.Padding(2);
            this.dtGrVwPurchaseLst.Name = "dtGrVwPurchaseLst";
            this.dtGrVwPurchaseLst.RowHeadersWidth = 82;
            this.dtGrVwPurchaseLst.RowTemplate.Height = 41;
            this.dtGrVwPurchaseLst.Size = new System.Drawing.Size(458, 253);
            this.dtGrVwPurchaseLst.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F);
            this.label1.Location = new System.Drawing.Point(22, 389);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 27);
            this.label1.TabIndex = 23;
            this.label1.Text = "Purchase List";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F);
            this.label2.Location = new System.Drawing.Point(22, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 27);
            this.label2.TabIndex = 24;
            this.label2.Text = "Payment Transactions";
            // 
            // gbTransactionManagement
            // 
            this.gbTransactionManagement.Controls.Add(this.dtGrVwPurchaseLst);
            this.gbTransactionManagement.Controls.Add(this.label7);
            this.gbTransactionManagement.Controls.Add(this.btnSearch);
            this.gbTransactionManagement.Controls.Add(this.txtBxSearchQuery);
            this.gbTransactionManagement.Controls.Add(this.label2);
            this.gbTransactionManagement.Controls.Add(this.label1);
            this.gbTransactionManagement.Controls.Add(this.dtGrVwTransactions);
            this.gbTransactionManagement.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F);
            this.gbTransactionManagement.Location = new System.Drawing.Point(14, 14);
            this.gbTransactionManagement.Margin = new System.Windows.Forms.Padding(4);
            this.gbTransactionManagement.Name = "gbTransactionManagement";
            this.gbTransactionManagement.Padding = new System.Windows.Forms.Padding(4);
            this.gbTransactionManagement.Size = new System.Drawing.Size(1055, 738);
            this.gbTransactionManagement.TabIndex = 25;
            this.gbTransactionManagement.TabStop = false;
            this.gbTransactionManagement.Text = "Transaction Management";
            // 
            // TransactionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 659);
            this.Controls.Add(this.gbTransactionManagement);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "TransactionsForm";
            this.Text = "Transaction Management Page";
            this.Load += new System.EventHandler(this.TransactionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtGrVwTransactions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGrVwPurchaseLst)).EndInit();
            this.gbTransactionManagement.ResumeLayout(false);
            this.gbTransactionManagement.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private TextBox txtBxSearchQuery;
        private Label label7;
        private Button btnSearch;
        private DataGridView dtGrVwTransactions;
        private DataGridView dtGrVwPurchaseLst;
        private Label label1;
        private Label label2;
        private GroupBox gbTransactionManagement;
    }
}