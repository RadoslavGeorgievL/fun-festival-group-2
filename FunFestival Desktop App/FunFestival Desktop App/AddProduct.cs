using Classes;
using Managers;
using Enums;
using System;
using System.Windows.Forms;

namespace FunFestival_Desktop_App
{
    public partial class AddProduct : Form
    {
        private ProductManager _productManager;

        public AddProduct(ProductManager productManager)
        {
            InitializeComponent();
            _productManager = productManager; // Assign the passed ProductManager instance
        }

        // ... other code ...

        private void button1_Click(object sender, EventArgs e)
        {
            string productName = tbProductName.Text;

            Product newProduct;

            ProductType productType;

            if (!decimal.TryParse(tbPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid price (decimal number).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(tbQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid quantity (whole number).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(tbVat.Text, out double vat))
            {
                MessageBox.Show("Please enter a valid vat (decimal number).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Enum.TryParse(cbCategory.Text, out productType))
            {
                MessageBox.Show("Please select a valid product type.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (rbWithVat.Checked)
            {
                decimal calculatedPrice = price + (price * ((decimal)vat / 100));
                //newProduct = new Product(Guid.NewGuid(), productName, calculatedPrice, quantity, productType, vat);
            }
            else
            {
                //newProduct = new Product(Guid.NewGuid(), productName, price, quantity, productType, vat);
            }

            try
            {
                //_productManager.CreateProduct(newProduct);
                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Clear input fields after successful addition
            tbProductName.Clear();
            tbPrice.Clear();
            tbQuantity.Clear();

            // Optionally, refocus on the first input field
            tbProductName.Focus();
        }
    }
}