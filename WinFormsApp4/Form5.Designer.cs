namespace WinFormsApp4
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            txtName = new TextBox();
            label2 = new Label();
            label4 = new Label();
            button2 = new Button();
            cmbRole = new ComboBox();
            txtWorkingDays = new TextBox();
            label3 = new Label();
            button1 = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PeachPuff;
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(cmbRole);
            panel1.Controls.Add(txtWorkingDays);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(39, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(804, 468);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // txtName
            // 
            txtName.Location = new Point(249, 92);
            txtName.Name = "txtName";
            txtName.Size = new Size(294, 27);
            txtName.TabIndex = 14;
            txtName.TextChanged += textBox1_TextChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(116, 147);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 13;
            label2.Text = "user roles";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(116, 92);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 12;
            label4.Text = "name";
            label4.Click += label4_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.MediumVioletRed;
            button2.Location = new Point(590, 278);
            button2.Name = "button2";
            button2.Size = new Size(129, 48);
            button2.TabIndex = 9;
            button2.Text = "Pay";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(249, 139);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(151, 28);
            cmbRole.TabIndex = 8;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // txtWorkingDays
            // 
            txtWorkingDays.Location = new Point(249, 197);
            txtWorkingDays.Name = "txtWorkingDays";
            txtWorkingDays.Size = new Size(294, 27);
            txtWorkingDays.TabIndex = 7;
            txtWorkingDays.TextChanged += textBox3_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(116, 200);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 4;
            label3.Text = "working Days";
            // 
            // button1
            // 
            button1.BackColor = Color.MediumVioletRed;
            button1.Location = new Point(590, 362);
            button1.Name = "button1";
            button1.Size = new Size(129, 48);
            button1.TabIndex = 1;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(281, 15);
            label1.Name = "label1";
            label1.Size = new Size(226, 38);
            label1.TabIndex = 0;
            label1.Text = "Monthly Salary ";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 537);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button1;
        private TextBox name;
        private Label label2;
        private TextBox txtWorkingDays;
        private Label label3;
        private ComboBox cmbRole;
        private Button button2;
        private TextBox txtTotalAmount;
        private Label label4;
        private TextBox txtName;
    }
}