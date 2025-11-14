using DataAccessLayer;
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

namespace FunFestival_Desktop_App
{
    public partial class Role : Form
    {
        private readonly RoleManager _roleManager;

        public Role()
        {
            InitializeComponent();
            var dal = new DAL();
            _roleManager = new RoleManager(new DBRole(dal));

            LoadRoles();
        }

        private void LoadRoles()
        {
            lb_Roles.Items.Clear();
            var roles = _roleManager.GetAllRoles();
            foreach (var role in roles)
            {
                lb_Roles.Items.Add($"{role.id}: {role.name}");
            }
        }

        private void bt_add_Click(object sender, EventArgs e)
        {
            string roleName = tbRoleName.Text.Trim();
            if (string.IsNullOrEmpty(roleName))
            {
                MessageBox.Show("Please enter a role name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _roleManager.CreateRole(roleName);
                MessageBox.Show("Role added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoles();
                tbRoleName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding role: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_edit_Click(object sender, EventArgs e)
        {
            if (lb_Roles.SelectedItem == null)
            {
                MessageBox.Show("Please select a role to edit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedRole = lb_Roles.SelectedItem.ToString();
            int roleId = int.Parse(selectedRole.Split(':')[0]);
            string newRoleName = tbRoleName.Text.Trim();

            if (string.IsNullOrEmpty(newRoleName))
            {
                MessageBox.Show("Please enter a new role name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _roleManager.EditRole(roleId, newRoleName);
                MessageBox.Show("Role updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoles();
                tbRoleName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating role: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_dellite_Click(object sender, EventArgs e)
        {
            if (lb_Roles.SelectedItem == null)
            {
                MessageBox.Show("Please select a role to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedRole = lb_Roles.SelectedItem.ToString();
            int roleId = int.Parse(selectedRole.Split(':')[0]);

            try
            {
                _roleManager.RemoveRole(roleId);
                MessageBox.Show("Role deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting role: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}