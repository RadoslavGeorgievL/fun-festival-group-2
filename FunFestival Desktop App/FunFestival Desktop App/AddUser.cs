using Classes;
using Managers;
using System;
using System.Windows.Forms;

namespace FunFestival_Desktop_App
{
    public partial class AddUser : Form
    {
        private UserManager _userManager;

        public AddUser(UserManager userManager)
        {
            InitializeComponent();
            _userManager = userManager;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) ||
                string.IsNullOrEmpty(textBox4.Text))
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
                FirstName = textBox1.Text,
                LastName = textBox2.Text,
                Email = textBox3.Text,
                password = textBox4.Text,
                PhoneNumber = textBox5.Text,
                DateOfBirth = Convert.ToDateTime(dateTimePicker1.Text),
                Gender = textBox7.Text,
                Role = comboBox1.Text,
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

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox7.Clear();
        }

        private void LoadRolesToComboBox()
        {
            try
            {
                List<string> roles = _userManager.GetAllRoles();

                comboBox1.Items.Clear();

                comboBox1.Items.AddRange(roles.ToArray());

                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading roles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddUser_Load(object sender, EventArgs e)
        {
            LoadRolesToComboBox();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void label8_DoubleClick(object sender, EventArgs e)
        {
        }
    }
}