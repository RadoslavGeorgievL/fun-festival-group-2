using Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FunFestival_Desktop_App
{
    public partial class EditUser : Form
    {
        private User _selectedUser;
        private UserManager _userManager;

        public EditUser(User selectedUser, UserManager userManager)
        {
            InitializeComponent();
            _selectedUser = selectedUser;
            _userManager = userManager;
            LoadUserDetailsForEdit();
        }

        private void EditUser_Load(object sender, EventArgs e)
        {
        }

        private void LoadUserDetailsForEdit()
        {
            textBox1.Text = _selectedUser.FirstName;
            textBox2.Text = _selectedUser.LastName;
            textBox3.Text = _selectedUser.Email;
            textBox5.Text = _selectedUser.PhoneNumber;
            textBox7.Text = _selectedUser.Gender;
            textBox8.Text = _selectedUser.Role;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Address existingAddress = new Address
            {
                AddressID = new Guid("8B3E1FBB-28CF-41C1-A572-4A21C7F87F09")
            };
            User user = new User
            {
                Userid = _selectedUser.Userid,
                FirstName = textBox1.Text,
                LastName = textBox2.Text,
                Email = textBox3.Text,
                password = _selectedUser.password,
                PhoneNumber = textBox5.Text,
                DateOfBirth = Convert.ToDateTime(dateTimePicker1.Text),
                Gender = textBox7.Text,
                Role = textBox8.Text,
                Address = existingAddress
            };

            try
            {
                _userManager.UpdateUser(user);
                MessageBox.Show("User added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
        }
    }
}