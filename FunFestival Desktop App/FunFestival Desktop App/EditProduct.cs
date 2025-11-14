using System;
using System.Windows.Forms;
using Classes;
using Managers; // Ensure you're using the correct namespace where Product and ProductManager are located.

namespace FunFestival_Desktop_App
{
    public partial class EditProduct : Form
    {
        private Product _selectedProduct;         // The product being edited
        private ProductManager _productManager;   // Manager to handle product operations

        // Constructor that accepts a Product and ProductManager
        public EditProduct(Product selectedProduct, ProductManager productManager)
        {
            InitializeComponent();
            _selectedProduct = selectedProduct;   // Store the selected product
            _productManager = productManager;     // Store the ProductManager instance
            LoadProductDetailsForEdit();          // Load product details into the form for editing
        }

        // Method to load product details into the form
        private void LoadProductDetailsForEdit()
        {
            // Assuming you have TextBoxes named tb_productName, tb_price, tb_quantity to display product details
            textBox1.Text = _selectedProduct.ProductName;
            textBox2.Text = _selectedProduct.Price.ToString();
            textBox3.Text = _selectedProduct.Quantity.ToString();
        }

        // Event handler for form load (optional)
        private void EditProduct_Load(object sender, EventArgs e)
        {
        }

        // Event handler for when the "Save" button is clicked
        private void bt_editpoduct_Click(object sender, EventArgs e)
        {
            SaveProductChanges();  // Save the changes made to the product
        }

        // Method to save changes made to the product
        private void SaveProductChanges()
        {
            // Validate and update the product with new values entered by the user
            _selectedProduct.ProductName = textBox1.Text;
            _selectedProduct.Price = decimal.Parse(textBox2.Text);   // Ensure the price is a valid double
            _selectedProduct.Quantity = int.Parse(textBox3.Text); // Ensure the quantity is a valid integer

            // Call the ProductManager to update the product in the database
            _productManager.UpdateProduct(_selectedProduct);

            // Show a confirmation message and close the form
            MessageBox.Show("Product updated successfully.");
            this.Close();  // Close the form after saving changes
        }
    }
}