using Classes.location;
using DataAccessLayer;
using ManagerClasses;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace FunFestival_Desktop_App
{
    public partial class StandForm : Form
    {
        private User currentUser;
        private LocationSpaceManager locationSpaceManager;

        public StandForm(User currentUser)
        {
            locationSpaceManager = new LocationSpaceManager(new DBLocationSpace());
            InitializeComponent();
            RefreshList();
            this.currentUser = currentUser;
        }

        private void RefreshList()
        {
            lsbStand.Items.Clear();
            List<Stand> stand = locationSpaceManager.GetStands();
            foreach (Stand standItem in stand)
            {
                lsbStand.Items.Add(standItem);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbName.Text) || String.IsNullOrEmpty(tbDeposit.Text) || String.IsNullOrEmpty(tbRent.Text) || String.IsNullOrEmpty(cmbstand.Text))
            {
                MessageBox.Show("Please fill in all fields");
            }
            else
            {
                string standname = tbName.Text;
                double deposit = Convert.ToDouble(tbDeposit.Text);
                double rent = Convert.ToDouble(tbRent.Text);
                string standcategory = cmbstand.Text;

                LocationSpace locationSpace = new LocationSpace(rent);

                Stand stand = new Stand(standname, standcategory, deposit, locationSpace.GetId());
                locationSpaceManager.CreateLocationSpace(locationSpace, stand, "sample");
                RefreshList();
            }
            MessageBox.Show("Stand Created");
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            HomeForm hf = new HomeForm(currentUser);
            hf.Show();
            this.Hide();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Stand? stand = (Stand)lsbStand.SelectedItem;
            if (stand != null)
            {
                Stand stands = new Stand(stand.GetId(), Convert.ToDouble(tbRent.Text), tbName.Text, cmbstand.Text, Convert.ToDouble(tbDeposit.Text), stand.LocationID);
                locationSpaceManager.UpdateStand(stands);

                MessageBox.Show($"Succecfully updated {stand.StandName}");
                RefreshList();
            }
            else
            {
                MessageBox.Show("Please select an stand");
            }
        }

        private void lsbStand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbStand.SelectedIndex != -1)
            {
                Stand stand = lsbStand.SelectedItem as Stand;
                btnUpdate.Visible = true;
                if (stand != null)
                {
                    tbName.Text = stand.StandName ?? string.Empty;
                    tbDeposit.Text = stand.Deposit.ToString();
                    tbRent.Text = stand.Rent.ToString();
                    cmbstand.Text = stand.StandCategory ?? string.Empty;
                }
                else
                {
                    tbName.Clear();
                    tbDeposit.Clear();
                    tbRent.Clear();
                    cmbstand.SelectedIndex = -1;
                }
            }
            else
            {
                tbName.Clear();
                tbDeposit.Clear();
                tbRent.Clear();
                cmbstand.SelectedIndex = -1;
            }
        }
    }
}