using AForge.Video.DirectShow;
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
    public partial class HomeForm : Form
    {
        private User currentUser;
        private VideoCaptureDevice videoDevice;
        public HomeForm(User user)
        {
            this.currentUser = user;
            InitializeComponent();
            ApplyRoleBasedAccess();

            toolTipCampSpot.Show("Camping Spot Page", pcBxCampSpot);

            toolTipUsers.Show("Users Page", pcBxUser);
            toolTipProduct.Show("Products Page", pcBoxProduct);
            toolTipStand.Show("Stand Page", pcBxStand);
            toolTipPayment.Show("Payment Page", pcBxPayment);
            toolTipTickets.Show("Tickets Page", pcBxTicket);
        }

        private void ApplyRoleBasedAccess()
        {
            if (currentUser.Role == "Admin")
            {
                EnableAllControls();
            }
            else if (currentUser.Role == "Cashier")
            {
                DisableAllControls();
                pcBxPayment.Enabled = true;
                pxBxCashierSys.Enabled = true;
            }
            else if (currentUser.Role == "Worker")
            {
                DisableAllControls();
                pcBoxProduct.Enabled = true;
                pcBxTicket.Enabled = true;
                pcBxCampSpot.Enabled = true;
                pcBxStand.Enabled = true;
            }
        }

        private void EnableAllControls()
        {
            foreach (Control control in Controls)
            {
                if (control is Button || control is PictureBox)
                {
                    control.Enabled = true;
                }
            }
        }

        private void DisableAllControls()
        {
            foreach (Control control in Controls)
            {
                if (control is Button || control is PictureBox)
                {
                    control.Enabled = false;
                }
            }
        }

        private Form? _currentForm = null;

        private void ShowForm(Form form)
        {
            if (_currentForm != null)
            {
                _currentForm.Hide();
            }
            PanelForForms.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            form.Size = PanelForForms.Size;
            PanelForForms.Controls.Add(form);
            form.Show();
            _currentForm = form;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TransactionsForm transactionsForm = new TransactionsForm(currentUser);
            transactionsForm.Show();
            this.Hide();
        }

        private void btnTicketsPage_Click(object sender, EventArgs e)
        {
            TicketsForm tf = new TicketsForm(currentUser);
            tf.Show();
            this.Hide();
        }

        private void btnStandPage_Click(object sender, EventArgs e)
        {
            StandForm sf = new StandForm(currentUser);
            sf.Show();
            this.Hide();
        }

        private void bt_Product_Click(object sender, EventArgs e)
        {
            Products products = new Products(currentUser);
            products.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserPage userPage = new UserPage(currentUser);
            userPage.Show();
            this.Hide();
        }

        private void btnCamping_Click(object sender, EventArgs e)
        {
            CampingSpotForm campingSpotForm = new CampingSpotForm(currentUser);
            campingSpotForm.Show();
            this.Hide();
        }

        private void pcBxUser_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.Fixed3D;
            ShutDownCamera();
            UserPage userPage = new UserPage(currentUser);
            ShowForm(userPage);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            ShutDownCamera();
            Festival festival = new Festival();
            ShowForm(festival);
        }

        private void pcBoxProduct_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.Fixed3D;
            pcBxUser.BorderStyle = BorderStyle.None;
            ShutDownCamera();
            Products products = new Products(currentUser);
            ShowForm(products);
        }

        private void pcBxStand_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.Fixed3D;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.None;
            ShutDownCamera();
            StandForm sf = new StandForm(currentUser);
            ShowForm(sf);
            
        }

        private void pcBxCampSpot_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.Fixed3D;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.None;
            ShutDownCamera();
            CampingSpotForm campingSpotForm = new CampingSpotForm(currentUser);
            ShowForm(campingSpotForm);
        }

        private void pcBxPayment_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.Fixed3D;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.None;
            ShutDownCamera();
            TransactionsForm transactionsForm = new TransactionsForm(currentUser);
            ShowForm(transactionsForm);
        }

        private void pcBxTicket_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.Fixed3D;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.None;
            ShutDownCamera();
            TicketsForm tf = new TicketsForm(currentUser);
            ShowForm(tf);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void pcBxCampSpot_MouseHover(object sender, EventArgs e)
        {
            toolTipCampSpot.Show("Camping Spot Page", pcBxCampSpot);
        }

        private void pcBxUser_MouseHover(object sender, EventArgs e)
        {
            toolTipUsers.Show("Users Page", pcBxUser);
        }

        private void pcBoxProduct_MouseHover(object sender, EventArgs e)
        {
            toolTipProduct.Show("Products Page", pcBoxProduct);
        }

        private void pcBxStand_MouseHover(object sender, EventArgs e)
        {
            toolTipStand.Show("Stand Page", pcBxStand);
        }

        private void pcBxPayment_MouseHover(object sender, EventArgs e)
        {
            toolTipPayment.Show("Payment Page", pcBxPayment);
        }

        private void pcBxTicket_MouseHover(object sender, EventArgs e)
        {
            toolTipTickets.Show("Tickets Page", pcBxTicket);
        }

        private void pcBxCampSpot_MouseEnter(object sender, EventArgs e)
        {
            pcBxCampSpot.Width += 10;
            pcBxCampSpot.Height += 10;
        }

        private void pcBxCampSpot_MouseLeave(object sender, EventArgs e)
        {
            pcBxCampSpot.Width -= 10;
            pcBxCampSpot.Height -= 10;
        }

        private void pcBoxProduct_MouseEnter(object sender, EventArgs e)
        {
            pcBoxProduct.Width += 10;
            pcBoxProduct.Height += 10;
        }

        private void pcBoxProduct_MouseLeave(object sender, EventArgs e)
        {
            pcBoxProduct.Width -= 10;
            pcBoxProduct.Height -= 10;
        }

        private void pcBxUser_MouseEnter(object sender, EventArgs e)
        {
            pcBxUser.Width += 10;
            pcBxUser.Height += 10;
        }

        private void pcBxUser_MouseLeave(object sender, EventArgs e)
        {
            pcBxUser.Width -= 10;
            pcBxUser.Height -= 10;
        }

        private void pcBxStand_MouseEnter(object sender, EventArgs e)
        {
            pcBxStand.Width += 10;
            pcBxStand.Height += 10;
        }

        private void pcBxStand_MouseLeave(object sender, EventArgs e)
        {
            pcBxStand.Width -= 10;
            pcBxStand.Height -= 10;
        }

        private void pcBxPayment_MouseEnter(object sender, EventArgs e)
        {
            pcBxPayment.Width += 10;
            pcBxPayment.Height += 10;
        }

        private void pcBxPayment_MouseLeave(object sender, EventArgs e)
        {
            pcBxPayment.Width -= 10;
            pcBxPayment.Height -= 10;
        }

        private void pcBxTicket_MouseEnter(object sender, EventArgs e)
        {
            pcBxTicket.Width += 10;
            pcBxTicket.Height += 10;
        }

        private void pcBxTicket_MouseLeave(object sender, EventArgs e)
        {
            pcBxTicket.Width -= 10;
            pcBxTicket.Height -= 10;
        }

        private void pxBxCashierSys_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pictureBox3.BorderStyle = BorderStyle.None;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.None;
            pxBxCashierSys.BorderStyle = BorderStyle.Fixed3D;
            ShutDownCamera();
            CashierSystemForm cashierSystemForm = new CashierSystemForm(currentUser);
            ShowForm(cashierSystemForm);
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pcBxTicket.BorderStyle = BorderStyle.None;
            pcBxStand.BorderStyle = BorderStyle.None;
            pcBxPayment.BorderStyle = BorderStyle.None;
            pictureBox3.BorderStyle = BorderStyle.Fixed3D;
            pcBxCampSpot.BorderStyle = BorderStyle.None;
            pcBoxProduct.BorderStyle = BorderStyle.None;
            pcBxUser.BorderStyle = BorderStyle.None;
            LocationForm sf = new LocationForm();
            ShutDownCamera();
            ShowForm(sf);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CashierSystemForm cashierSystemForm = new CashierSystemForm(currentUser);
            ShowForm(cashierSystemForm);
        }
        
        private void ShutDownCamera()
        {
            if (videoDevice != null && videoDevice.IsRunning)
            {
                videoDevice.SignalToStop();
                videoDevice = null;
            }
        }
    }
}