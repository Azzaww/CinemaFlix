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
    public partial class Form1 : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var username = textBox1.Text;
            var password = textBox2.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) )
            {
                MessageBox.Show("Username dan Password wajib diisi!");
                return;
            }

            var user = db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);

            if (user == null)
            {
                MessageBox.Show("Username dan Password tidak ditemukan!");
                return;
            }

            Session.UserId = user.UserID;
            Session.FullName = user.FullName;
            Session.UserRole = user.Role;

            this.Hide();


            if (user.Role == "Admin")
            {
                new AdminMainForm().Show();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new SignUp().Show();
        }
    }
}
