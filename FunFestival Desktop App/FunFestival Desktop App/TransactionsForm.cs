using Classes;
using ManagerClasses;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Managers;

namespace FunFestival_Desktop_App
{
    public partial class TransactionsForm : Form
    {
        private User currentUser;
        private PaymentTransactionManager transactionManager;
        private PaymentTransaction newPayment;
        private UserManager userManager;

        public TransactionsForm(User currentUser)
        {
            var dal = new DAL();
            var dbPaymentTransaction = new DBPaymentTransaction(dal);
            transactionManager = new PaymentTransactionManager(dbPaymentTransaction); userManager = new UserManager(new DBUser());

            InitializeComponent();
            this.currentUser = currentUser;
        }

        private void LoadProduct(Product product)
        {
            if (product != null)
            {
                dtGrVwPurchaseLst.DataSource = null;
                DataTable dt = new DataTable();

                dt.Columns.Add("ID", typeof(Guid));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Price", typeof(double));
                dt.Columns.Add("Quantity", typeof(int));

                dtGrVwPurchaseLst.DataSource = dt;

                DataRow dr = dt.NewRow();
                dr["ID"] = product.GetId();
                dr["Name"] = product.ProductName;
                dr["Price"] = product.Price;
                dr["Quantity"] = product.Quantity;

                dt.Rows.Add(dr);
            }
        }

        private void LoadTransaction(PaymentTransaction pt)
        {
            if (pt != null)
            {
                dtGrVwTransactions.DataSource = null;
                DataTable dt = new DataTable();

                dt.Columns.Add("ID", typeof(Guid));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Transaction_Status", typeof(int));

                dtGrVwTransactions.DataSource = dt;

                DataRow dr = dt.NewRow();
                dr["ID"] = pt.GetTransactionId();
                dr["Name"] = pt.GetName();
                dr["Transaction_Status"] = pt.GetTransactionStatus();

                dt.Rows.Add(dr);
            }
        }

        private bool IsDouble(string number)
        {
            double result = 0;

            if (double.TryParse(number, out result))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsGuid(string number)
        {
            Guid result;

            if (Guid.TryParse(number, out result))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void TransactionsForm_Load(object sender, EventArgs e)
        {
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //if (IsGuid(txtBxSearchQuery.Text))
            //{
            //    Guid id = Guid.Parse(txtBxSearchQuery.Text);

            //    PaymentTransaction paymentTransaction = null;
            //    List<PaymentTransaction> userTransactions = null;

            //    try
            //    {
            //        paymentTransaction = transactionManager.GetTransactionByTransactionId(id);

            //        try
            //        {
            //            userTransactions = transactionManager.GetTransactionsByUserId(id);
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show("Error fetching user transactions:\n" + ex.Message);
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error fetching payment transaction:\n" + ex.Message);
            //    }
            //    finally
            //    {
            //        if (userTransactions != null)
            //        {
            //            label1.Text = "User Transactions";
            //            foreach (PaymentTransaction t in userTransactions)
            //            {
            //                LoadTransaction(t);
            //            }
            //            MessageBox.Show("User payment transactions have been found!");
            //        }
            //        else if (paymentTransaction != null)
            //        {
            //            label1.Text = "Payment Transaction Information";
            //            LoadTransaction(paymentTransaction);

            //            foreach (Product p in paymentTransaction.GetPurchasedProducts())
            //            {
            //                LoadProduct(p);
            //            }

            //            MessageBox.Show("Payment Transaction found!");
            //        }
            //        else
            //        {
            //            MessageBox.Show("No payment transactions relating to this id have been found!");
            //        }
            //    }

            //}
            //else
            //{
            //    MessageBox.Show("Please provide a valid Id!");
            //}
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            HomeForm hf = new HomeForm(currentUser);
            hf.Show();
            this.Hide();
        }
    }
}