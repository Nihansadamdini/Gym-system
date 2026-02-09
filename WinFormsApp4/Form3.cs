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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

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
            // 1. Create an instance of your Login Form (Form6)
            Form6 loginForm = new Form6();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close this Admin Form
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Create an instance of your Login Form
            Form7 loginForm = new Form7();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close this Admin Form
            this.Close();
        }
    }
}
