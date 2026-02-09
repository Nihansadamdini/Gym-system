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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            LoadMembers();
        }

        private void Form6_Load(object sender, EventArgs e)
        {

            LoadMembers();
        }

        private void LoadMembers()
        {
            dataGridView1.DataSource = DatabaseHelper.GetMembers();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DatabaseHelper.AddMember(
                txtName.Text,
                int.Parse(txtAge.Text),
                txtGender.Text,
                txtPhone.Text
            );

            MessageBox.Show("Member Added Successfully");
            LoadMembers();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["MemberId"].Value
                );

                DatabaseHelper.DeleteMember(id);
                MessageBox.Show("Member Deleted");
                LoadMembers();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Create an instance of your Login Form (Form1)
            Form1 loginForm = new Form1();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close this Admin Form
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            // 1. Create an instance of your Login Form (Form2)
            Form3 loginForm = new Form3();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close or Hide the current Admin Form 
            this.Close();
        }
    }
}



