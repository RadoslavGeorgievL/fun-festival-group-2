using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer;
using Classes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Classes.location;
using ManagerClasses;

namespace FunFestival_Desktop_App
{
    public partial class Festival : Form
    {
        private DBFestival _dbFestival;

        private DBLocationSpace _dbLocationSpace;

        private AlgorithmManager _algorithmManager;

        private List<byte[]> photoBytesList = new List<byte[]>();

        private List<Classes.Festival> festivals = new List<Classes.Festival>();

        private List<Guid> LocationIDs = new List<Guid>();

        public Festival()
        {
            InitializeComponent();
            var dal = new DAL();
            _dbFestival = new DBFestival();
            _dbLocationSpace = new DBLocationSpace();
            _algorithmManager = new AlgorithmManager();
            InitializeForm();
        }

        public void AddPhoto(byte[] photo)
        {
            try
            {
                photoBytesList.Insert(0, photo);

                using (MemoryStream ms = new MemoryStream(photo))
                {
                    Image img = Image.FromStream(ms);

                    PictureBox pictureBox = new PictureBox
                    {
                        Image = img,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Width = 150,
                        Height = 150,
                        Margin = new Padding(5),
                    };
                    flpPhotos.Controls.Add(pictureBox);
                    flpPhotos.Controls.SetChildIndex(pictureBox, 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadPhotos(List<byte[]> photos)
        {
            flpPhotos.Controls.Clear();

            foreach (var photo in photos)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(photo))
                    {
                        Image img = Image.FromStream(ms);

                        PictureBox pictureBox = new PictureBox
                        {
                            Image = img,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            Width = 150,
                            Height = 150,
                            Margin = new Padding(5),
                        };
                        pictureBox.MouseDown += (sender, e) =>
                        {
                            if (e.Button == MouseButtons.Right)
                            {
                                flpPhotos.Controls.Remove(pictureBox);
                                photoBytesList.Remove(photo);
                            }
                        };
                        flpPhotos.Controls.Add(pictureBox);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeForm()
        {
            lbFestivalSearchResult.Items.Clear();
            tbFestivalName.Text = "";
            tbSearchFestivalName.Text = "";
            tbSingleTicketPrice.Text = "";
            tbTotalTickets.Text = "";
            tbGroupPrice.Text = "";
            tbFestivalSize.Text = "";
            flpPhotos.Controls.Clear();
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
            btnDeleteFestival.Visible = false;
            btnSave.Visible = false;
            btnCreateFestival.Visible = true;
            festivals = _dbFestival.GetAllFestivals();
            clbLocations.DataSource = _dbLocationSpace.GetLocationSpaces();
            clbLocations.DisplayMember = "LocationAddress";
            clbLocations.Height = 32;
            lbFestivalSearchResult.Items.AddRange(festivals.ToArray());
            lbFestivalSearchResult.DisplayMember = "Name";
            lbFestivalSearchResult.SelectedIndex = -1;
        }

        private void btnCreateFestival_Click(object sender, EventArgs e)
        {
            var festival = new Classes.Festival(
                Guid.NewGuid(),
                tbFestivalName.Text,
                dtpStartDate.Value,
                dtpEndDate.Value,
                Convert.ToDouble(tbFestivalSize.Text),
                Convert.ToInt32(tbSingleTicketPrice.Text),
                LocationIDs,
                null,
                true,
                Convert.ToDouble(tbSingleTicketPrice.Text),
                Convert.ToDouble(tbGroupPrice.Text) // Ensure .Text is used here
            );
            _dbFestival.CreateFestival(festival);
            lbFestivalSearchResult.Items.Add(festival);
            lbFestivalSearchResult.DisplayMember = "Name";
            _dbFestival.SavePhotoToDatabase(festival.FestivalID, photoBytesList);
            InitializeForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Choose Photo";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    byte[] photoBytes = File.ReadAllBytes(filePath);
                    AddPhoto(photoBytes);
                    photoBytesList.Add(photoBytes);
                }
            }
        }

        private void lbFestivalSearchResult_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbFestivalSearchResult.SelectedItem != null)
            {
                var selectedFestival = (Classes.Festival)lbFestivalSearchResult.SelectedItem;
                tbFestivalName.Text = selectedFestival.Name;
                dtpStartDate.Value = selectedFestival.StartDate;
                dtpEndDate.Value = selectedFestival.EndDate;
                tbSingleTicketPrice.Text = selectedFestival.price.ToString();
                tbGroupPrice.Text = selectedFestival.groupPrice.ToString();
                tbTotalTickets.Text = selectedFestival.NumberOfTickets.ToString();
                tbFestivalSize.Text = selectedFestival.FestivalSize.ToString();
                LocationIDs = _dbFestival.GetFestivalLocations(selectedFestival.FestivalID);
                btnDeleteFestival.Visible = true;
                btnSave.Visible = true;
                btnCreateFestival.Visible = false;
                flpPhotos.Controls.Clear();
                photoBytesList.Clear();
                var photos = _dbFestival.GetPhotosFromDatabase(selectedFestival);
                LoadPhotos(photos);
                foreach (var photo in photos)
                {
                    photoBytesList.Add(photo);
                }
            }
        }

        private void btnDeleteFestival_Click(object sender, EventArgs e)
        {
            var selectedFestival = (Classes.Festival)lbFestivalSearchResult.SelectedItem;
            selectedFestival.IsActive = false;
            _dbFestival.UpdateFestival(selectedFestival);
            InitializeForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var selectedFestival = (Classes.Festival)lbFestivalSearchResult.SelectedItem;
            selectedFestival.StartDate = dtpStartDate.Value;
            selectedFestival.EndDate = dtpEndDate.Value;
            selectedFestival.Name = tbFestivalName.Text;
            selectedFestival.price = Convert.ToDouble(tbSingleTicketPrice.Text);
            selectedFestival.groupPrice = Convert.ToDouble(tbGroupPrice.Text);
            selectedFestival.SetLocationIDs(LocationIDs);
            if (selectedFestival.pictures != null)
            {
                var photosToDelete = selectedFestival.pictures.Where(p => !photoBytesList.Contains(p)).ToList();
                var photosToAdd = photoBytesList.Where(p => !selectedFestival.pictures.Contains(p)).ToList();
                foreach (var photo in photosToDelete)
                {
                    _dbFestival.RemovePhotoFromDatabase(selectedFestival.FestivalID, photo);
                }
                _dbFestival.SavePhotoToDatabase(selectedFestival.FestivalID, photosToAdd);
            }

            _dbFestival.UpdateFestival(selectedFestival);
            _dbFestival.UpdateFestivalLocations(selectedFestival);

            InitializeForm();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void tbSearchFestivalName_TextChanged(object sender, EventArgs e)
        {
            lbFestivalSearchResult.Items.Clear();
            foreach (var festival in festivals.Where(f => f.Name.ToLower().Contains(tbSearchFestivalName.Text.ToLower())))
            {
                lbFestivalSearchResult.Items.Add(festival);
            }
        }

        private void btnAddLocation_Click(object sender, EventArgs e)
        {
            var LID = clbLocations.SelectedValue;
            LocationIDs.Add((Guid)LID);
        }

        private void clbLocations_Click(object sender, EventArgs e)
        {
            clbLocations.Parent = this;
            clbLocations.Location = new Point(160, 12);
            clbLocations.Size = new Size(800, 700);
            clbLocations.BringToFront();
            foreach (Control control in this.Controls)
            {
                if (control != clbLocations)
                {
                    control.Enabled = false;

                    if (control is Panel || control is System.Windows.Forms.Button || control is Label || control is System.Windows.Forms.TextBox || control is ListBox)
                    {
                        control.BackColor = Color.FromArgb(128, control.BackColor.R, control.BackColor.G, control.BackColor.B);
                    }
                }
            }
            for (int i = 0; i < clbLocations.Items.Count; i++)
            {
                var item = clbLocations.Items[i] as LocationSpace;
                if (item != null && LocationIDs.Contains(item.GetId()))
                {
                    clbLocations.SetItemChecked(i, true);
                }
            }
        }

        private void clbLocations_MouseLeave(object sender, EventArgs e)
        {
            ExtractCheckedLocations();
            if (LocationIDs.Count != 0)
            {
                var Locations = _dbLocationSpace.GetLocations(LocationIDs);
                var totalTicket = _algorithmManager.RecommendTicketAmount(Locations);
                tbTotalTickets.Text = Convert.ToString(totalTicket);
                tbFestivalSize.Text = Convert.ToString(_algorithmManager.RecommendSize(Locations, totalTicket));
            }
            RestoreControls();
        }

        private void RestoreControls()
        {
            clbLocations.Parent = gbCreate;
            clbLocations.Location = new Point(206, 152);
            clbLocations.Size = new Size(368, 32);
            foreach (Control control in this.Controls)
            {
                control.Enabled = true;
                if (control is Panel || control is System.Windows.Forms.Button || control is Label || control is System.Windows.Forms.TextBox || control is ListBox)
                {
                    control.BackColor = SystemColors.Control;
                }
            }
        }

        private void ExtractCheckedLocations()
        {
            LocationIDs.Clear();
            foreach (var item in clbLocations.CheckedItems)
            {
                var location = (LocationSpace)item;
                LocationIDs.Add(location.GetId());
            }
        }

        private void lblTotalTicket_Click(object sender, EventArgs e)
        {
        }
    }
}