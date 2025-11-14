using Classes.location;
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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FunFestival_Desktop_App
{
    public partial class CampingSpotForm : Form
    {
        private User currentUser;
        private LocationSpaceManager locationSpaceManager;
        public List<LocationSpace> locations;

        public CampingSpotForm(User user)
        {
            locationSpaceManager = new LocationSpaceManager(new DBLocationSpace());
            InitializeComponent();
            RefreshList();
            currentUser = user;
            locations = locationSpaceManager.GetLocationSpaces();
            cbLocations.DataSource = locations;
            cbLocations.DisplayMember = "LocationAddress";
        }

        private void RefreshList()
        {
            lsbCampingSpot.Items.Clear();
            List<CampingSpot> campingSpots = locationSpaceManager.GetCampingSpots();
            foreach (CampingSpot spotitem in campingSpots)
            {
                lsbCampingSpot.Items.Add(spotitem);
            }
            lsbCampingSpot.DisplayMember = "CampingSpotName";
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbRent.Text) || String.IsNullOrEmpty(tbRent.Text))
            {
                MessageBox.Show("Please fill in all fields");
            }
            else
            {
                string name = Convert.ToString(tbName.Text);
                double rent = Convert.ToDouble(tbRent.Text);
                double size = Convert.ToDouble(tbSize.Text);
                LocationSpace l = (LocationSpace)cbLocations.SelectedItem;
                bool haselectricity = Electricity.Checked;

                CampingSpot campingSpot = new CampingSpot(size, haselectricity, l.GetId(), name);
                locationSpaceManager.CreateCampingSpot(l, campingSpot);
                RefreshList();
            }
            MessageBox.Show("campingSpot Created");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            CampingSpot? campingSpot = (CampingSpot)lsbCampingSpot.SelectedItem;
            if (campingSpot != null)
            {
                CampingSpot campingSpots = new CampingSpot(campingSpot.GetId(), Convert.ToDouble(tbRent.Text), Convert.ToDouble(tbSize.Text), Electricity.Checked, campingSpot.LocationID, "sample");
                locationSpaceManager.UpdateCampingSpot(campingSpots);

                MessageBox.Show($"Succecfully updated camping spot");
                RefreshList();
            }
            else
            {
                MessageBox.Show("Please select an campingspot");
            }
        }

        private void lsbCampingSpot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbCampingSpot.SelectedIndex != -1)
            {
                CampingSpot campingspot = lsbCampingSpot.SelectedItem as CampingSpot;
                btnUpdate.Visible = true;
                if (campingspot != null)
                {
                    tbRent.Text = campingspot.Rent.ToString();
                    tbSize.Text = campingspot.Size.ToString();
                    tbName.Text = campingspot.CampingSpotName;
                    cbLocations.SelectedItem = locations.Find(x => x.GetId() == campingspot.LocationID);
                    Electricity.Checked = campingspot.hasElectricity;
                }
                else
                {
                    tbRent.Clear();
                    tbSize.Clear();
                    tbName.Clear();
                    Electricity = null;
                }
            }
            else
            {
                tbRent.Clear();
                tbSize.Clear();
                tbName.Clear();
                Electricity = null;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            HomeForm hf = new HomeForm(currentUser);
            hf.Show();
            this.Hide();
        }

        private void cbFestivals_TextChanged(object sender, EventArgs e)
        {
        }

        private void cbFestivals_KeyUp(object sender, KeyEventArgs e)
        {
        }

        private void lblLocation_Click(object sender, EventArgs e)
        {
        }
    }
}