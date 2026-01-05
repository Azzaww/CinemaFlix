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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CinemaFlix
{
    public partial class MasterGenreForm : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public MasterGenreForm()
        {
            InitializeComponent();
        }

        private void MasterGenreForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Genres.OrderBy(g => g.GenreName).ToList();
            bindingSource1.AddNew();
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            if (string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(richTextBox1.Text))
            {
                MessageBox.Show("Genre data is required!");
                return;
            }


            if (bindingSource1.Current is Genres g)
            {

                db.Genres.AddOrUpdate(g);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);
            }


        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Genres g)
            {
                if (e.ColumnIndex == edit.Index) e.Value = "Edit";
                if (e.ColumnIndex == delete.Index) e.Value = "Delete";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Genres g)
            {
                if (e.ColumnIndex == edit.Index)
                {
                    var selectGenre = db.Genres.AsNoTracking().FirstOrDefault(f => f.GenreID == g.GenreID);
                    bindingSource1.DataSource = selectGenre;

                }

                if (e.ColumnIndex == delete.Index)
                {
                    var message = MessageBox.Show("Are you sure to delete this row", "Confirmation", MessageBoxButtons.YesNo);
                    if (message == DialogResult.Yes)
                    {
                        var selectGenre = db.Genres.Find(g.GenreID);

                        db.Genres.Remove(selectGenre);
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
            dataGridView1.DataSource = db.Genres.Where(f => f.GenreName.Contains(textBox1.Text)).ToList();
        }
    }
}
