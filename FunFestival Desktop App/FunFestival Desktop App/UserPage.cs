using Classes;
using DataAccessLayer;
using Interfaces;
using ManagerClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QRCoder.PayloadGenerator;

namespace FunFestival_Desktop_App
{
    public partial class UserPage : Form
    {
        private User currentUser;
        private UserManager _userManager;
        private RoleManager _roleManager;

        public UserPage(User currentUser)
        {
            InitializeComponent();
            _userManager = new UserManager(new DBUser());
            _roleManager = new RoleManager(new DBRole(new DAL()));
            this.currentUser = currentUser;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddUser addUser = new AddUser(_userManager);
            addUser.Show();
        }

        private void LoadUsers()
        {
            List<User> users = _userManager.GetAllUsers();
            DisplayUsers(users);
            LoadRoles();
        }

        private void LoadRoles()
        {
            try
            {
                var roles = _roleManager.GetAllRoles();

                cbRole.Items.Clear();
                foreach (var role in roles)
                {
                    cbRole.Items.Add(role.name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading roles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayUsers(List<User> users)
        {
            lb_Users.Items.Clear();
            foreach (var user in users)
            {
                lb_Users.Items.Add(user);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            HomeForm hf = new HomeForm(currentUser);
            hf.Show();
            this.Hide();
        }

        private void UserPage_Load_1(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbFirstName.Text) || string.IsNullOrEmpty(tbLastName.Text) || string.IsNullOrEmpty(tbEmail.Text) ||
               string.IsNullOrEmpty(tbPassword.Text))
            {
                MessageBox.Show("Please fill in the required fields (First Name, Last Name, Email, and Password).");
                return;
            }

            Address existingAddress = new Address
            {
                AddressID = new Guid("8B3E1FBB-28CF-41C1-A572-4A21C7F87F09")
            };

            User user = new User
            {
                Userid = Guid.NewGuid(),
                FirstName = tbFirstName.Text,
                LastName = tbLastName.Text,
                Email = tbEmail.Text,
                password = tbPassword.Text,
                PhoneNumber = tbPhoneNumber.Text,
                DateOfBirth = Convert.ToDateTime(dtpDateOfBirth.Text),
                Gender = tbGender.Text,
                Role = cbRole.Text,
                Address = existingAddress
            };

            try
            {
                _userManager.CreateUser(user, user.password);
                MessageBox.Show("User added successfully!");
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lb_Users.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a user to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User selectedUser = lb_Users.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Invalid user selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbFirstName.Text) ||
                string.IsNullOrWhiteSpace(tbLastName.Text) ||
                string.IsNullOrWhiteSpace(tbEmail.Text))

            {
                MessageBox.Show("Please fill in all required fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedUser.FirstName = tbFirstName.Text;
            selectedUser.LastName = tbLastName.Text;
            selectedUser.Email = tbEmail.Text;
            selectedUser.password = tbPassword.Text;
            selectedUser.PhoneNumber = tbPhoneNumber.Text;
            selectedUser.DateOfBirth = dtpDateOfBirth.Value;
            selectedUser.Gender = tbGender.Text;
            selectedUser.Role = cbRole.Text;

            try
            {
                _userManager.UpdateUser(selectedUser);
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_dellite_Click(object sender, EventArgs e)
        {
            if (lb_Users.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a user to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User selectedUser = lb_Users.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Invalid user selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmResult = MessageBox.Show(
                $"Are you sure you want to delete the user '{selectedUser.FirstName} {selectedUser.LastName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    _userManager.DeleteUser(selectedUser.Userid);
                    MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PopulateFields(User user)
        {
            tbFirstName.Text = user.FirstName ?? string.Empty;
            tbLastName.Text = user.LastName ?? string.Empty;
            tbEmail.Text = user.Email ?? string.Empty;
            tbPassword.Text = user.password ?? string.Empty;
            tbPhoneNumber.Text = user.PhoneNumber ?? string.Empty;
            tbGender.Text = user.Gender ?? string.Empty;
            cbRole.Text = user.Role ?? string.Empty;
            dtpDateOfBirth.Value = (user.DateOfBirth != null) ? user.DateOfBirth : DateTime.Now;
        }

        private void ClearFields()
        {
            tbFirstName.Clear();
            tbLastName.Clear();
            tbEmail.Clear();
            tbPassword.Clear();
            tbPhoneNumber.Clear();
            tbGender.Clear();
            cbRole.SelectedIndex = -1;
            dtpDateOfBirth.Value = DateTime.Now;
        }

        private void lb_Users_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lb_Users.SelectedIndex != -1)
            {
                User selectedUser = lb_Users.SelectedItem as User;
                bt_dellite.Visible = true;
                btnUpdate.Visible = true;
                if (selectedUser != null)
                {
                    PopulateFields(selectedUser);
                }
            }
            else
            {
                ClearFields();
            }
        }

        private void label8_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Role role = new Role();
            role.Show();
        }
    }
}