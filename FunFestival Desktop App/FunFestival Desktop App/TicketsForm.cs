using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ManagerClasses;
using DataAccessLayer;
using Classes;
using QRCoder;
using ZXing.Windows.Compatibility;
using AForge.Video;
using AForge.Video.DirectShow;

namespace FunFestival_Desktop_App
{
    public partial class TicketsForm : Form
    {
        private User currentUser;
        private TicketManager ticketManager = new TicketManager();
        private DBTicket dbTicket = new DBTicket();
        private QRManager qrManager = new QRManager();
        private System.Windows.Forms.Timer scanTimer;
        private VideoCaptureDevice videoDevice;
        private FilterInfoCollection videoDevices;

        public TicketsForm(User currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            //test
        }

        private void btnCalculatePrice_Click(object sender, EventArgs e)
        {
            //int numberOfPeople = (int)nudNumberOfPeople.Value;
            //ticketManager.CreateTicket(numberOfPeople);
            //dbTicket.CreateTicket(ticketManager.GetNewistTicket(), Guid.Parse(tbUserIDToCreateTicket.Text));
            //double price = ticketManager.GetNewistTicket().CalculatePrice();
            //var id = ticketManager.GetNewistTicket().ticketID;
            //tbTicketInfo.Text = "Ticket ID: " + id.ToString() + "\r\n" + "Number of People: " + numberOfPeople + "\r\n" + "Price: " + price;
            //string qrCodeData = qrManager.GenerateQRCode(id.ToString());
            //using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(qrCodeData.Split(',')[1])))
            //{
            //    pbQRCode.Image = Image.FromStream(ms);
            //}
        }

        private void lbTicketsSearchResults_DoubleClick(object sender, EventArgs e)
        {
            //Guid ticketID = Guid.Parse(tbID.Text);
            //double ticketPrice = dbTicket.GetTicketByID(ticketID).CalculatePrice();
            //List<Guid> userIDs = dbTicket.GetUserIDByTicketID(ticketID);
            //string userID = dbTicket.GetTheUserIDByTicketID(ticketID).ToString();
            //string userIDText = string.Join(Environment.NewLine, userIDs);
            //lblUserID.Text = "User ID: " + userID;
            //lblTicketID.Text = "Ticket ID: " + ticketID.ToString();
            //lblPrice.Text = "Ticket Price: " + ticketPrice.ToString();
            //if (dbTicket.GetTicketByID(ticketID).ticketUsed == false)
            //{
            //    if (dbTicket.GetTicketByID(ticketID).ticketSuspended)
            //    {
            //        lblStatue.Text = "Ticket Suspended: Yes";
            //    }
            //    else
            //    {
            //        lblStatue.Text = "Ticket Suspended: No";
            //    }
            //}
            //else
            //{
            //    lblStatue.Text = "Ticket Statue: Used";
            //}
            //tcTicket.SelectedTab = tpExecuteTicket;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (tbID.Text == "")
            //    {
            //        MessageBox.Show("Please enter the text box.");
            //        return;
            //    }
            //    else if (dbTicket.GetTicketByID(Guid.Parse(tbID.Text)) != null)
            //    {
            //        Ticket ticket = dbTicket.GetTicketByID(Guid.Parse(tbID.Text));
            //        Guid userID = dbTicket.GetTheUserIDByTicketID(Guid.Parse(tbID.Text));
            //        if (ticket != null)
            //        {
            //            tcTicket.SelectedTab = tpExecuteTicket;
            //            lblUserID.Text = "User ID: " + userID.ToString();
            //            lblTicketID.Text = "Ticket ID: " + ticket.ticketID.ToString();
            //            lblPrice.Text = "Ticket Price: " + ticket.CalculatePrice().ToString();
            //            if (ticket.ticketUsed == false)
            //            {
            //                if (ticket.ticketSuspended)
            //                {
            //                    lblStatue.Text = "Ticket Suspended: Yes";
            //                }
            //                else
            //                {
            //                    lblStatue.Text = "Ticket Suspended: No";
            //                }
            //            }
            //            else
            //            {
            //                lblStatue.Text = "Ticket Statue: Used";
            //            }
            //            return;
            //        }
            //        MessageBox.Show("Ticket not found");
            //    }
            //    else
            //    {
            //        List<Ticket> tickets = dbTicket.GetTicketsByUserID(Guid.Parse(tbID.Text));
            //        lbTicketsSearchResults.Items.Clear();
            //        foreach (Ticket t in tickets)
            //        {
            //            lbTicketsSearchResults.Items.Add(t.ticketID);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            Guid ticketID = Guid.Parse(tbID.Text);
            if (dbTicket.GetTicketByID(ticketID).ticketSuspended == false)
            {
                dbTicket.SuspendTicket(ticketID);
            }
            else
            {
                dbTicket.UnSuspendTicket(ticketID);
            }

            if (dbTicket.GetTicketByID(ticketID).ticketSuspended == true)
            {
                lblStatue.Text = "Ticket Suspended: Yes";
            }
            else
            {
                lblStatue.Text = "Ticket Suspended: No";
            }
        }

        private void btnUsed_Click(object sender, EventArgs e)
        {
            Guid ticketID = Guid.Parse(tbID.Text);
            ticketManager.UseTicket(ticketID);
            lblStatue.Text = "Ticket Statue: Used";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            tcTicket.SelectedTab = tpSearchAndBuy;
            tbID.Clear();
            pictureBoxCamera.Image = null;
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (videoDevices.Count > 0)
            {
                videoDevice = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoDevice.NewFrame += VideoDevice_NewFrame;
                videoDevice.Start();

                scanTimer = new System.Windows.Forms.Timer();
                scanTimer.Interval = 500;
                scanTimer.Tick += ScanTimer_Tick;
                scanTimer.Start();
            }
            else
            {
                MessageBox.Show("error");
            }
        }

        private void TicketForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            HomeForm homeForm = new HomeForm(currentUser);
            homeForm.Show();
        }

        private void pbQRCode_Click(object sender, EventArgs e)
        {
        }

        private void btnCalculatePrice_Click_1(object sender, EventArgs e)
        {
        }

        private void TicketsForm_Load(object sender, EventArgs e)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (videoDevices.Count > 0)
            {
                videoDevice = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoDevice.NewFrame += VideoDevice_NewFrame;
                videoDevice.Start();

                scanTimer = new System.Windows.Forms.Timer();
                scanTimer.Interval = 500;
                scanTimer.Tick += ScanTimer_Tick;
                scanTimer.Start();
            }
            else
            {
                MessageBox.Show("error");
            }
        }

        private void VideoDevice_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            pictureBoxCamera.Image = frame;
        }

        private void ScanTimer_Tick(object sender, EventArgs e)
        {
            if (pictureBoxCamera.Image != null)
            {
                Bitmap bitmap = new Bitmap(pictureBoxCamera.Image);
                var reader = new BarcodeReader();
                var result = reader.Decode(bitmap);

                if (result != null)
                {
                    tbID.Text = result.Text;
                    Ticket ticket = dbTicket.GetTicketByID(Guid.Parse(tbID.Text));
                    if (ticket != null)
                    {
                        Guid userID = dbTicket.GetTheUserIDByTicketID(Guid.Parse(tbID.Text));
                        tcTicket.SelectedTab = tpExecuteTicket;
                        lblUserID.Text = "User ID: " + userID.ToString();
                        lblTicketID.Text = "Ticket ID: " + ticket.GetId().ToString();
                        lblPrice.Text = "Ticket Price: " + ticket.CalculatePrice().ToString();
                        if (ticket.ticketUsed == false)
                        {
                            if (ticket.ticketSuspended)
                            {
                                lblStatue.Text = "Ticket Suspended: Yes";
                            }
                            else
                            {
                                lblStatue.Text = "Ticket Suspended: No";
                            }
                        }
                        else
                        {
                            lblStatue.Text = "Ticket Statue: Used";
                        }
                    }
                    if (videoDevice != null && videoDevice.IsRunning)
                    {
                        videoDevice.SignalToStop();
                        videoDevice = null;
                    }
                    scanTimer.Stop();
                }
            }
        }

        private void TicketsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoDevice != null && videoDevice.IsRunning)
            {
                videoDevice.SignalToStop();
                videoDevice = null;
            }
        }

        private void btnReScan_Click(object sender, EventArgs e)
        {
            tbID.Clear();
            pictureBoxCamera.Image = null;
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (videoDevices.Count > 0)
            {
                videoDevice = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoDevice.NewFrame += VideoDevice_NewFrame;
                videoDevice.Start();

                scanTimer = new System.Windows.Forms.Timer();
                scanTimer.Interval = 500;
                scanTimer.Tick += ScanTimer_Tick;
                scanTimer.Start();
            }
            else
            {
                MessageBox.Show("error");
            }
        }
    }
}