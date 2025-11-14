using Classes;
using Classes.location;
using DataAccessLayer;
using ManagerClasses;
using OpenCvSharp;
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
    public partial class LocationForm : Form
    {
        private DBLocationSpace _dbLocationSpace;
        private LocationSpaceManager locationSpaceManager;

        public LocationForm()
        {
            InitializeComponent();
            _dbLocationSpace = new DBLocationSpace();
            locationSpaceManager = new LocationSpaceManager(_dbLocationSpace);
            RefreshList();
        }

        private void RefreshList()
        {
            lsbLocations.Items.Clear();
            List<LocationSpace> locations = locationSpaceManager.GetLocationSpaces();
            foreach (LocationSpace l in locations)
            {
                lsbLocations.Items.Add(l);
            }
            lsbLocations.DisplayMember = "LocationAddress";
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbAddress.Text) || String.IsNullOrEmpty(nudRent.Text))
            {
                MessageBox.Show("Please fill in all fields");
            }
            else
            {
                string address = Convert.ToString(tbAddress.Text);
                double rent = Convert.ToDouble(nudRent.Text);
                LocationSpace locationSpace = new LocationSpace(address, rent);
                RefreshList();
            }
            MessageBox.Show("campingSpot Created");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            LocationSpace? l = (LocationSpace)lsbLocations.SelectedItem;
            if (l != null)
            {
                LocationSpace location = new LocationSpace(l.GetId(), Convert.ToDouble(nudRent.Text), tbAddress.Text);
                locationSpaceManager.UpdateLocationSpace(location);
                RefreshList();
            }
            else
            {
                MessageBox.Show("Please select a Location Space");
            }
        }

        private void ClearFields()
        {
            tbAddress.Clear();
            nudRent.Value = 0;
        }

        private void lsbLocations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbLocations.SelectedIndex != -1)
            {
                LocationSpace selectedLocation = lsbLocations.SelectedItem as LocationSpace;
                btnUpdate.Visible = true;
                if (selectedLocation != null)
                {
                    tbAddress.Text = selectedLocation.LocationAddress;
                    nudRent.Text = selectedLocation.Rent.ToString();
                }
                else
                {
                    ClearFields();
                }
            }
            else
            {
                ClearFields();
            }
        }
    }
}