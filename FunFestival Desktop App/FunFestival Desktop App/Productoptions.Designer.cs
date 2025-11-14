namespace FunFestival_Desktop_App
{
    partial class Productoptions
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
            bt_edit = new Button();
            bt_delete = new Button();
            SuspendLayout();
            // 
            // bt_edit
            // 
            bt_edit.Location = new Point(64, 272);
            bt_edit.Name = "bt_edit";
            bt_edit.Size = new Size(202, 51);
            bt_edit.TabIndex = 3;
            bt_edit.Text = "Edit";
            bt_edit.UseVisualStyleBackColor = true;
            bt_edit.Click += bt_edit_Click_1;
            // 
            // bt_delete
            // 
            bt_delete.Location = new Point(64, 103);
            bt_delete.Name = "bt_delete";
            bt_delete.Size = new Size(202, 51);
            bt_delete.TabIndex = 2;
            bt_delete.Text = "Delete";
            bt_delete.UseVisualStyleBackColor = true;
            bt_delete.Click += bt_delete_Click_1;
            // 
            // Productoptions
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 450);
            Controls.Add(bt_edit);
            Controls.Add(bt_delete);
            Name = "Productoptions";
            Text = "Productoptions";
            Load += Productoptions_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button bt_edit;
        private Button bt_delete;
    }
}