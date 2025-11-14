using Classes;
using DataAccessLayer;
using Enums;
using Interfaces;
using Managers;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace FunFestival_Desktop_App
{
    public partial class Products : Form
    {
        private User currentUser;
        private ProductManager productManager;

        public Products(User user)
        {
            this.currentUser = user;
            InitializeComponent();
            productManager = new ProductManager(new DBProduct(new DAL()));
        }

        private void LoadProducts()
        {
            List<Product> products = productManager.GetAllProducts();
            loadProducts();
        }

        private void PopulateFields(Product product)
        {
            tbProductName.Text = product.ProductName;
            tbPrice.Text = product.Price.ToString("F2");
            tbQuantity.Text = product.Quantity.ToString();
            tbVat.Text = product.ProductVat.ToString("F2");
            cbCategory.Text = product.Type.ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            HomeForm hf = new HomeForm(currentUser);
            hf.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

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
                newProduct = new Product(Guid.NewGuid(), productName, calculatedPrice, lblCategory.TabIndex, quantity, productType, vat);
            }
            else
            {
                newProduct = new Product(Guid.NewGuid(), productName, price, quantity, lblCategory.TabIndex, productType, vat);
            }

            try
            {
                productManager.CreateProduct(newProduct);
                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tbProductName.Clear();
            tbPrice.Clear();
            tbQuantity.Clear();

            tbProductName.Focus();
        }

        private void loadProducts()
        {
            lb_Products.Items.Clear();
            List<Product> products = productManager.GetAllProducts();

            foreach (var product in products)
            {
                lb_Products.Items.Add(product);
            }
        }

        private void bt_editpoduct_Click(object sender, EventArgs e)
        {
            if (lb_Products.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product selectedProduct = lb_Products.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Invalid product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbProductName.Text) ||
                !decimal.TryParse(tbPrice.Text, out decimal price) ||
                !int.TryParse(tbQuantity.Text, out int quantity) ||
                !double.TryParse(tbVat.Text, out double vat) ||
                !Enum.TryParse(cbCategory.Text, out ProductType productType))
            {
                MessageBox.Show("Please enter valid details for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedProduct.ProductName = tbProductName.Text;
            selectedProduct.Price = price;
            selectedProduct.Quantity = quantity;

            selectedProduct.ProductVat = vat;
            selectedProduct.Type = productType;

            try
            {
                productManager.UpdateProduct(selectedProduct);
                MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_dellite_Click(object sender, EventArgs e)
        {
            if (lb_Products.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product selectedProduct = lb_Products.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Invalid product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmResult = MessageBox.Show(
                $"Are you sure you want to delete the product '{selectedProduct.ProductName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    productManager.DeleteProduct(selectedProduct.GetId());
                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadProducts();

                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lb_Products_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lb_Products.SelectedIndex != -1)
            {
                Product selectedProduct = lb_Products.SelectedItem as Product;
                bt_dellite.Visible = true;
                bt_editpoduct.Visible = true;
                if (selectedProduct != null)
                {
                    PopulateFields(selectedProduct);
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

        private void ClearFields()
        {
            tbProductName.Clear();
            tbPrice.Clear();
            tbQuantity.Clear();
            tbVat.Clear();
            cbCategory.SelectedIndex = -1;
        }

        private void Products_Load(object sender, EventArgs e)
        {
            loadProducts();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}