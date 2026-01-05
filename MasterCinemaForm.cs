using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaFlix
{
    public partial class MasterCinemaForm : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public MasterCinemaForm()
        {
            InitializeComponent();
        }

        private void MasterCinemaForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Cinemas.OrderBy(c => c.CinemaName).ToList();
            bindingSource1.AddNew();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text) || numericUpDown1.Value == -1
                || string.IsNullOrEmpty (richTextBox1.Text))
            {
                MessageBox.Show("Cinema data is required!");
                return;
            }


            if (!textBox4.Text.All(char.IsDigit) || textBox4.Text.Length < 10 || textBox4.Text.Length > 15)
            {
                MessageBox.Show("Phone number must be numeric (10-15 digits)");
                return;
            }

            if (bindingSource1.Current is Cinemas c)
            {
                db.Cinemas.AddOrUpdate(c);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Cinemas c)
            {
                if (e.ColumnIndex == edit.Index) e.Value = "Edit";
                if (e.ColumnIndex == delete.Index) e.Value = "Delete";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Cinemas c)
            {
                if (e.ColumnIndex == edit.Index)
                {
                    var selectCinema = db.Cinemas.AsNoTracking().FirstOrDefault(f => f.CinemaID == c.CinemaID);
                    bindingSource1.DataSource = selectCinema;

                }

                if (e.ColumnIndex == delete.Index)
                {
                    var message = MessageBox.Show("Are you sure to delete this row", "Confirmation", MessageBoxButtons.YesNo);
                    if (message == DialogResult.Yes)
                    {
                        var selectCinema = db.Cinemas.Find(c.CinemaID);

                        db.Cinemas.Remove(selectCinema);
                        db.SaveChanges();

                        OnLoad(EventArgs.Empty);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bindingSource1.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Cinemas.Where(f => f.CinemaName.Contains(textBox1.Text)).ToList();
        }
    }
}
