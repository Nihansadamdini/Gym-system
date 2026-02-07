using System;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;           // iTextSharp 5 භාවිතා කරන්න
using iTextSharp.text.pdf;

namespace WinFormsApp4
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            LoadRoles();
        }

        void LoadRoles()
        {
            cmbRole.Items.Add("Receptionist");
            cmbRole.Items.Add("Coach");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Create an instance of your Login Form (Form2)
            Form2 loginForm = new Form2();

            // 2. Show the Login Form
            loginForm.Show();

            // 3. Close or Hide the current Admin Form 
            this.Close();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string role = cmbRole.Text;
                int days = int.Parse(txtWorkingDays.Text);
                double perDay = GetPerDaySalary(role);
                double total = perDay * days;

                // Database එකට Save කිරීම
                bool success = DatabaseHelper.SaveSalaryReceipt(name, role, days, perDay, total, DateTime.Now.ToString("yyyy-MM-dd"));

                if (success)
                {
                    GenerateSalaryPDF(name, role, days, perDay, total);
                }
                else
                {
                    MessageBox.Show("Database Save Error!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        double GetPerDaySalary(string role)
        {
            if (role == "Receptionist") return 2000;
            if (role == "Coach") return 2500;
            return 0;
        }

        public void GenerateSalaryPDF(string name, string role, int days, double perDay, double total)
        {
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Receipts");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, $"Receipt_{name}.pdf");

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    doc.Add(new Paragraph("GYM MANAGEMENT SYSTEM - SALARY RECEIPT"));
                    doc.Add(new Paragraph("----------------------------------------"));
                    doc.Add(new Paragraph($"Name: {name}"));
                    doc.Add(new Paragraph($"Role: {role}"));
                    doc.Add(new Paragraph($"Days: {days}"));
                    doc.Add(new Paragraph($"Total: Rs. {total:N2}"));
                    doc.Add(new Paragraph($"Date: {DateTime.Now}"));

                    doc.Close();
                }
                MessageBox.Show("PDF එක සාර්ථකව සැකසුවා!");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Error: " + ex.Message);
            
        }
            }



    private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}



        