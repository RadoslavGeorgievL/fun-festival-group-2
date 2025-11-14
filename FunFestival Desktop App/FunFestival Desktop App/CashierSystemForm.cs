using Classes;
using Interfaces;
using ManagerClasses;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Managers;
using Enums;
using ZXing.Windows.Compatibility;
using AForge.Video;
using AForge.Video.DirectShow;

namespace FunFestival_Desktop_App
{
    public partial class CashierSystemForm : Form
    {
        private BalanceManager balanceManager;
        private PaymentTransactionManager trManager;
        private ProductManager productManager;
        private User currentUser;
        private List<Product> cart;
        private List<Product> searchResults;
        private System.Windows.Forms.Timer scanTimer;
        private VideoCaptureDevice videoDevice;
        private FilterInfoCollection videoDevices;

        public CashierSystemForm(User user)
        {
            this.balanceManager = new BalanceManager(new DBBalance(new DAL()));
            this.trManager = new PaymentTransactionManager(new DBPaymentTransaction(new DAL()));
            this.productManager = new ProductManager(new DBProduct(new DAL()));
            this.currentUser = user;
            InitializeComponent();
            LoadProductTypes();
            LoadPaymentMethods();
            this.cart = new List<Product>();
            this.searchResults = new List<Product>();
        }

        private decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (Product p in this.cart)
            {
                total += p.Price;
            }

            return total;
        }

        public Product GetProductFromResults()
        {
            if (lsBxResultsSel.SelectedIndex > -1)
            {
                foreach (Product product in searchResults)
                {
                    if (lsBxResultsSel.SelectedItem.ToString().Contains(product.ProductName))
                    {
                        return product;
                    }
                    else
                    {
                        return null;
                    }
                }
            }

            return null;
        }

        public void LoadProductTypes()
        {
            cmBxCategory.Items.Add("Food");
            cmBxCategory.Items.Add("Drink");
            cmBxCategory.Items.Add("Electronic");
        }

        public void LoadPaymentMethods()
        {
            cmBxPayMeth.Items.Add("Wallet");
        }

        public void LoadResults()
        {
            foreach (Product p in this.searchResults)
            {
                lsBxResultsSel.Items.Add(p);
            }
        }

        private void ClearFormInfo()
        {
            this.searchResults.Clear();
            this.cart.Clear();
            chLsBxCart.Items.Clear();
            lsBxResultsSel.Items.Clear();
        }

        private void ConvertCartToList()
        {
            foreach (Product p in lsBxResultsSel.Items)
            {
                this.cart.Add(p);
            }
        }

        private void btnGoToChOt_Click(object sender, EventArgs e)
        {
            tbPrSelection.SelectedTab = tbCheckOut;
        }

        private void addSelPrCartBtn_Click(object sender, EventArgs e)
        {
            if (lsBxResultsSel.SelectedIndex != -1)
            {
                if (numUpDownSel.Value > 0)
                {
                    Product selectedProduct = (Product)lsBxResultsSel.SelectedItem;
                    selectedProduct.Quantity = (int)numUpDownSel.Value;

                    var productInCart = cart.FirstOrDefault(p => p.ProductName == selectedProduct.ProductName);
                    if (productInCart != null)
                    {
                        productInCart.Quantity += selectedProduct.Quantity;
                    }
                    else
                    {
                        cart.Add(selectedProduct);
                        chLsBxCart.Items.Add(selectedProduct);
                    }

                    RefreshCartDisplay();
                }
                else
                {
                    MessageBox.Show("The quantity must be above 0!");
                }
            }
            else
            {
                MessageBox.Show("No product was selected!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (chLsBxCart.CheckedItems.Count > 0)
            {
                List<Product> selectedProducts = new List<Product>();

                foreach (var item in chLsBxCart.CheckedItems)
                {
                    if (item is Product product)
                    {
                        selectedProducts.Add(product);
                    }
                }

                try
                {
                    if (!String.IsNullOrEmpty(tbWalletID.Text))
                    {
                        Balance bal = balanceManager.GetBalanceById(Guid.Parse(tbWalletID.Text));
                        if (bal.Amount >= CalculateTotal())
                        {
                            bal.DeductAmount(CalculateTotal());
                            bool resultWal = balanceManager.UpdateBalance(bal);

                            foreach (var product in selectedProducts)
                            {
                                trManager.LogProductTransaction(product, currentUser.Userid, product.Quantity, bal.BalanceId);
                            }

                            if (!resultWal)
                            {
                                MessageBox.Show("An unexpected error has occurred!");
                            }
                            else
                            {
                                MessageBox.Show("Transaction complete!");

                                foreach (var product in selectedProducts)
                                {
                                    cart.Remove(product);
                                }
                                RefreshCartDisplay();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Insufficient wallet value!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("There are no selected items inside of the cart!");
            }
        }

        private void CallSearch()
        {
            if (!String.IsNullOrWhiteSpace(txtBxSearchPr.Text))
            {
                lsBxResultsSel.Items.Clear();
                try
                {
                    if (!string.IsNullOrEmpty(txtBxSearchPr.Text) && string.IsNullOrEmpty(cmBxCategory.Text))
                    {
                        this.searchResults = productManager.SearchProduct(null, txtBxSearchPr.Text);
                        LoadResults();
                    }
                    else if (string.IsNullOrEmpty(txtBxSearchPr.Text) && !string.IsNullOrEmpty(cmBxCategory.Text))
                    {
                        if (Enum.TryParse(cmBxCategory.Text, true, out ProductType pt))
                        {
                            this.searchResults = productManager.SearchProduct(null, pt.ToString());
                            LoadResults();
                        }
                        else
                        {
                            MessageBox.Show("Invalid category selected.");
                        }
                    }
                    else if (!string.IsNullOrEmpty(txtBxSearchPr.Text) && !string.IsNullOrEmpty(cmBxCategory.Text))
                    {
                        if (Enum.TryParse(cmBxCategory.Text, true, out ProductType pt))
                        {
                            this.searchResults = productManager.SearchProduct(pt, txtBxSearchPr.Text);
                            LoadResults();
                        }
                        else
                        {
                            MessageBox.Show("Invalid category selected.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please fill in one of the search options!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void txtBxSearchPr_TextChanged(object sender, EventArgs e)
        {
            CallSearch();
        }

        private void cmBxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            CallSearch();
        }

        private void chLsBxCart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chLsBxCart.SelectedIndex > -1)
            {
                numUpDownCart.ValueChanged -= numUpDownCart_ValueChanged;

                Product selectedProduct = (Product)chLsBxCart.SelectedItem;
                numUpDownCart.Value = selectedProduct.Quantity;

                numUpDownCart.ValueChanged += numUpDownCart_ValueChanged;
            }
        }

        private void numUpDownCart_ValueChanged(object sender, EventArgs e)
        {
            if (chLsBxCart.SelectedIndex > -1)
            {
                Product selectedProduct = (Product)chLsBxCart.SelectedItem;

                var productFromCart = this.cart.FirstOrDefault(p => p.ProductName == selectedProduct.ProductName);
                if (productFromCart != null)
                {
                    productFromCart.Quantity = (int)numUpDownCart.Value;
                    RefreshCartDisplay();
                }
            }
            else
            {
                MessageBox.Show("Please select a product of which you\n would like to change the quantity!");
            }
        }

        private void RefreshCartDisplay()
        {
            chLsBxCart.Items.Clear();
            foreach (var item in cart)
            {
                chLsBxCart.Items.Add(item);
            }
        }

        private void CashierSystemForm_Load(object sender, EventArgs e)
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
                    tbWalletID.Text = result.Text;
                    scanTimer.Stop();
                    if (videoDevice != null && videoDevice.IsRunning)
                    {
                        videoDevice.SignalToStop();
                        videoDevice = null;
                    }
                }
            }
        }

        private void btnReScan_Click(object sender, EventArgs e)
        {
            tbWalletID.Clear();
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