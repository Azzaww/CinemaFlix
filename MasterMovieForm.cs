using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaFlix
{
    public partial class MasterMovieForm : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public MasterMovieForm()
        {
            InitializeComponent();
        }

        private void MasterMovieForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Movies
    .OrderByDescending(m => m.ReleaseDate)
    .ToList();
            genresBindingSource.DataSource = db.Genres.ToList();
            genresBindingSource.AddNew();
            bindingSource1.AddNew();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Movies movies)
            {
                if (e.ColumnIndex == genresDataGridViewTextBoxColumn.Index) e.Value = movies.Genres.GenreName;
                if (e.ColumnIndex == releaseDateDataGridViewTextBoxColumn.Index) e.Value = movies.ReleaseDate.ToString("dd MMM yyyy");
                if (e.ColumnIndex == durationDataGridViewTextBoxColumn.Index) e.Value = movies.Duration + " Minutes";
                if (e.ColumnIndex == ageRatingDataGridViewTextBoxColumn.Index)
                {
                    string rating = movies.AgeRating;

                    switch (rating)
                    {
                        case "G": e.Value = "SU"; break;
                        case "PG": e.Value = "7+"; break;
                        case "PG-13": e.Value = "13+"; break;
                        case "R": e.Value = "17+"; break;
                        case "NC-17": e.Value = "21+"; break;
                        default: e.Value = rating; break;
                    }
                }

                if (e.ColumnIndex == edit.Index) e.Value = "Edit";
                if (e.ColumnIndex == delete.Index) e.Value = "Delete";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || numericUpDown1.Value == -1 ||
                string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || comboBox1.SelectedIndex == -1)
               
            {
                MessageBox.Show("Movies data is required!"); 
                return;
            }

            if (bindingSource1.Current is Movies movies)
            {
                movies.GenreID = Convert.ToInt32(comboBox1.SelectedValue);
                movies.ReleaseDate = dateTimePicker1.Value;

                db.Movies.AddOrUpdate(movies);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Movies movies)
            {
                if(e.ColumnIndex == edit.Index)
                {
                   var selectMovie = db.Movies.AsNoTracking().FirstOrDefault(f => f.MovieID == movies.MovieID);
                    bindingSource1.DataSource = selectMovie;
                    comboBox1.SelectedValue = selectMovie.GenreID;
                    dateTimePicker1.Value = selectMovie.ReleaseDate;
                   
                }

                if(e.ColumnIndex == delete.Index)
                {
                    var message = MessageBox.Show("Are you sure to delete this row", "Confirmation", MessageBoxButtons.YesNo);
                    if (message == DialogResult.Yes)
                    {
                        var selectMovie = db.Movies.Find(movies.MovieID);

                       db.Movies.Remove(selectMovie);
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

        //search
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Movies.Where(f => f.Title.Contains(textBox1.Text)).ToList();
        }
    }
}
