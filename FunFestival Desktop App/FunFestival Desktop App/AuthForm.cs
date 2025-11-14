using DataAccessLayer;

namespace FunFestival_Desktop_App
{
    public partial class AuthForm : Form
    {
        private readonly DBUser _dbUser;

        public AuthForm()
        {
            InitializeComponent();
            var dal = new DAL();
            _dbUser = new DBUser();
        }

        private void chkBxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBxShowPass.Checked)
            {
                txtBxPass.UseSystemPasswordChar = false;
            }
            else
            {
                txtBxPass.UseSystemPasswordChar = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //HomeForm hf = new HomeForm();
            //hf.Show();
            //this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtBxEmail.Text;
            string password = txtBxPass.Text;

            UserManager userManager = new UserManager(new DBUser());
            User user = userManager.UserLogin(email, password);

            if (user != null)
            {
                HomeForm hf = new HomeForm(user);
                hf.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect email or password.");
            }
        }

        private void AuthForm_Load(object sender, EventArgs e)
        {

        }
    }
}