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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["Id"].Value);

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Accessories WHERE Id=@id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadAccessories();
            MessageBox.Show("Accessory Deleted");
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            LoadAccessories();
        }

        private void LoadAccessories()
        {
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT * FROM Accessories";

                var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText =
                "SELECT * FROM Accessories WHERE AccessoryName LIKE @search";

                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;
            }
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["Id"].Value);

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText =
                "UPDATE Accessories SET AccessoryName=@name, Quantity=@qty, UpdatedDate=@date WHERE Id=@id";

                cmd.Parameters.AddWithValue("@name", txtAccessoryName.Text);
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            LoadAccessories();
            MessageBox.Show("Accessory Updated");
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText =
                "INSERT INTO Accessories (AccessoryName, Quantity, UpdatedDate) " +
                "VALUES (@name, @qty, @date)";

                cmd.Parameters.AddWithValue("@name", txtAccessoryName.Text);
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));

                cmd.ExecuteNonQuery();
            }

            LoadAccessories();
            MessageBox.Show("Accessory Added Successfully");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            txtAccessoryName.Text =
                dataGridView1.CurrentRow.Cells["AccessoryName"].Value.ToString();

            txtQuantity.Text =
                dataGridView1.CurrentRow.Cells["Quantity"].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            Form3 loginForm = new Form3();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close or Hide the current Admin Form 
            this.Close();
        }
    }
}

