using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            LoadMembers();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers()
        {
            dataGridView1.DataSource = DatabaseHelper.GetMembers();

            // Make Grid READ ONLY
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Create an instance of your Login Form (Form1)
            Form1 loginForm = new Form1();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close this Admin Form
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMembers();
        }
    }
}
