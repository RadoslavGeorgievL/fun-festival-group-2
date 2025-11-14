    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

namespace FunFestival_Desktop_App
{
    public partial class Useroptions : Form
    {
        private User _selectedUser;
        private UserManager _userManager;

        public Useroptions(User selectedUser, UserManager userManager)
        {
            InitializeComponent();
            _selectedUser = selectedUser;
            _userManager = userManager;
            LoadUserDetails();
        }

        private void LoadUserDetails()
        {

        }

        private void bt_delete_Click(object sender, EventArgs e)
        {
            // Confirmation before deleting
            var result = MessageBox.Show("Are you sure you want to delete this user?", "Delete Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                // Perform deletion
                _userManager.DeleteUser(_selectedUser.Userid);
                MessageBox.Show("User deleted successfully.");
                this.Close();  // Close the form after deletion
            }
        }

        private void bt_edit_Click(object sender, EventArgs e)
        {
            // Open an edit form or handle inline edit logic here
            EditUser editUser = new EditUser(_selectedUser, _userManager);
            editUser.Show();
        }

        private void Useroptions_Load(object sender, EventArgs e)
        {

        }
    }
}

