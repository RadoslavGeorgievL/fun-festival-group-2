namespace FunFestival_Desktop_App
{
    partial class Useroptions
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
            bt_delete = new Button();
            bt_edit = new Button();
            SuspendLayout();
            // 
            // bt_delete
            // 
            bt_delete.Location = new Point(78, 136);
            bt_delete.Name = "bt_delete";
            bt_delete.Size = new Size(202, 51);
            bt_delete.TabIndex = 0;
            bt_delete.Text = "Delete";
            bt_delete.UseVisualStyleBackColor = true;
            bt_delete.Click += bt_delete_Click;
            // 
            // bt_edit
            // 
            bt_edit.Location = new Point(78, 305);
            bt_edit.Name = "bt_edit";
            bt_edit.Size = new Size(202, 51);
            bt_edit.TabIndex = 1;
            bt_edit.Text = "Edit";
            bt_edit.UseVisualStyleBackColor = true;
            bt_edit.Click += bt_edit_Click;
            // 
            // Useroptions
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(377, 431);
            Controls.Add(bt_edit);
            Controls.Add(bt_delete);
            Name = "Useroptions";
            Text = "Useroptions";
            Load += Useroptions_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button bt_delete;
        private Button bt_edit;
    }
}