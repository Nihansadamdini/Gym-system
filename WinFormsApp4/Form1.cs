namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
        }

        bool isPasswordVisible = false;


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            // 1. Hardcoded Admin Check
            if (user == "admin" && pass == "admin123")
            {
                Form2 adminForm = new Form2();
                adminForm.Show();
                this.Hide();
                return;
            }

            // 2. Database Check for others
            string role = DatabaseHelper.ValidateUser(user, pass);

            if (role == "Receptionist")
            {
                Form3 recepForm = new Form3();
                recepForm.Show();
                this.Hide();
            }
            else if (role == "Coach")
            {
                Form4 coachForm = new Form4();
                coachForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

    
        }
    }

