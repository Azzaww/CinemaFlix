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
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
            string fullName = Session.FullName; 

         
            string now = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");

            label1.Text = $"Welcome, {fullName} - {now}";
        }

        private void genreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<MasterGenreForm>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new MasterGenreForm { MdiParent = this }.Show();
            }
        }

        private void movieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<MasterMovieForm>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new MasterMovieForm { MdiParent = this }.Show();
            }
        }

        private void cinemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<MasterCinemaForm>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new MasterCinemaForm { MdiParent = this }.Show();
            }
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void studioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<MasterStudioForm>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new MasterStudioForm { MdiParent = this }.Show();
            }
        }

        private void showtimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<MasterShowtimeForm>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new MasterShowtimeForm { MdiParent = this }.Show(); 
            }
        }

        private void promoCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<MasterPromoCode>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new MasterPromoCode { MdiParent = this }.Show();
            }
        }

        private void changeShowtimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = MdiChildren.OfType<ChangeShowtime>().FirstOrDefault();
            if (form != null)
            {
                form.Activate();
            }
            else
            {
                new ChangeShowtime { MdiParent = this }.Show();
            }
        }
    }
}
