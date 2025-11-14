using Classes;
using Managers;
using System;
using System.Windows.Forms;

namespace FunFestival_Desktop_App
{
    public partial class Productoptions : Form
    {
        private Product _selectedProduct;      // The selected product
        private ProductManager _productManager; // The manager that handles product operations

        // Constructor to initialize the form with a selected product and product manager
        public Productoptions(Product selectedProduct, ProductManager productManager)
        {
            InitializeComponent();
            _selectedProduct = selectedProduct;  // Store the selected product
            _productManager = productManager;    // Store the ProductManager instance
        }

        private void Productoptions_Load(object sender, EventArgs e)
        {
        }

        private void bt_edit_Click_1(object sender, EventArgs e)
        {
            EditProduct editProductForm = new EditProduct(_selectedProduct, _productManager);
            editProductForm.Show();  // Display the edit form
        }

        private void bt_delete_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete this product?", "Delete Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                // Perform deletion through ProductManager
                _productManager.DeleteProduct(_selectedProduct.GetId());
                MessageBox.Show("Product deleted successfully.");
                this.Close();  // Close the form after deletion
            }
        }
    }
}