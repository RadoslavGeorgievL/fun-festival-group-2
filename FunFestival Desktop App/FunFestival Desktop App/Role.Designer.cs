namespace FunFestival_Desktop_App
{
    partial class Role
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
            this.lb_Roles = new System.Windows.Forms.ListBox();
            this.bt_dellite = new System.Windows.Forms.Button();
            this.bt_edit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbRoleName = new System.Windows.Forms.TextBox();
            this.bt_add = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lb_Roles
            // 
            this.lb_Roles.FormattingEnabled = true;
            this.lb_Roles.ItemHeight = 20;
            this.lb_Roles.Location = new System.Drawing.Point(19, 173);
            this.lb_Roles.Name = "lb_Roles";
            this.lb_Roles.Size = new System.Drawing.Size(278, 264);
            this.lb_Roles.TabIndex = 26;
            // 
            // bt_dellite
            // 
            this.bt_dellite.Location = new System.Drawing.Point(153, 459);
            this.bt_dellite.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bt_dellite.Name = "bt_dellite";
            this.bt_dellite.Size = new System.Drawing.Size(90, 27);
            this.bt_dellite.TabIndex = 40;
            this.bt_dellite.Text = "Dell";
            this.bt_dellite.UseVisualStyleBackColor = true;
            this.bt_dellite.Click += new System.EventHandler(this.bt_dellite_Click);
            // 
            // bt_edit
            // 
            this.bt_edit.Location = new System.Drawing.Point(45, 459);
            this.bt_edit.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bt_edit.Name = "bt_edit";
            this.bt_edit.Size = new System.Drawing.Size(90, 27);
            this.bt_edit.TabIndex = 39;
            this.bt_edit.Text = "Edit";
            this.bt_edit.UseVisualStyleBackColor = true;
            this.bt_edit.Click += new System.EventHandler(this.bt_edit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 20);
            this.label1.TabIndex = 31;
            this.label1.Text = "Name";
            // 
            // tbRoleName
            // 
            this.tbRoleName.Location = new System.Drawing.Point(128, 69);
            this.tbRoleName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbRoleName.Name = "tbRoleName";
            this.tbRoleName.Size = new System.Drawing.Size(121, 27);
            this.tbRoleName.TabIndex = 28;
            // 
            // bt_add
            // 
            this.bt_add.Location = new System.Drawing.Point(89, 120);
            this.bt_add.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bt_add.Name = "bt_add";
            this.bt_add.Size = new System.Drawing.Size(90, 27);
            this.bt_add.TabIndex = 27;
            this.bt_add.Text = "Add";
            this.bt_add.UseVisualStyleBackColor = true;
            this.bt_add.Click += new System.EventHandler(this.bt_add_Click);
            // 
            // Role
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 600);
            this.Controls.Add(this.lb_Roles);
            this.Controls.Add(this.bt_dellite);
            this.Controls.Add(this.bt_edit);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbRoleName);
            this.Controls.Add(this.bt_add);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Role";
            this.Text = "Role";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListBox lb_Roles;
        private Button bt_dellite;
        private Button bt_edit;
        private Label label1;
        private TextBox tbRoleName;
        private Button bt_add;
    }
}