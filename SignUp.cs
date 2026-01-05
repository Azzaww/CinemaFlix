using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaFlix
{
    public partial class SignUp : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public SignUp()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var username = textBox1.Text;
            var fullName = textBox4.Text;
            var phone = textBox6.Text;
            var employeeID = textBox5.Text;
            var password = textBox2.Text;

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(employeeID) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("All fields are required!");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters!");
                return;
            }

            if (!phone.All(char.IsDigit) || phone.Length < 10 || phone.Length > 15)
            {
                MessageBox.Show("Phone number must be numeric (10–15 digits)!");
                return;
            }

            var checkUsername = db.Users.FirstOrDefault(u => u.Username == username);
            if (checkUsername != null)
            {
                MessageBox.Show("Username is already taken!");
                return;
            }

            string role = "Cashier";  

            var user = new Users
            {
                Username = username,
                FullName = fullName,
                PhoneNumber = phone,
                EmployeeID = employeeID,
                Role = role,
                Password = password,
                CreatedAt = DateTime.Now
            };

            db.Users.Add(user);
            db.SaveChanges();

            MessageBox.Show("Registration successful!");

          
            this.Hide();
            new Form1().Show();
        }
    }
}
