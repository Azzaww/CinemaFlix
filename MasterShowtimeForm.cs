using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaFlix
{
    public partial class MasterShowtimeForm : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public MasterShowtimeForm()
        {
            InitializeComponent();
        }

        private void MasterShowtimeForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Showtimes
    .OrderBy(s => s.ShowDate)
    .ThenBy(s => s.ShowTime)
    .ToList();
            moviesBindingSource.DataSource = db.Movies.ToList();
            var studioList = db.Studios
        .Select(s => new
        {
            s.StudioID,
            DisplayName = s.Cinemas.CinemaName + " - " + s.StudioNumber
        })
        .ToList();

            comboBox2.DataSource = studioList;
            comboBox2.DisplayMember = "DisplayName";
            comboBox2.ValueMember = "StudioID";

            studiosBindingSource.DataSource = studioList;

            bindingSource1.AddNew();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Showtimes st)
            {
                if (e.ColumnIndex == moviesDataGridViewTextBoxColumn.Index) e.Value = st.Movies.Title;
                if (e.ColumnIndex == studiosDataGridViewTextBoxColumn.Index)
                {
                    var studio = st.Studios;

                    if (studio != null && studio.Cinemas != null)
                    {
                        e.Value = $"Studio {studio.StudioNumber} - {studio.Cinemas.CinemaName}";
                    }
                    else
                    {
                        e.Value = "-";
                    }
                }
                if (e.ColumnIndex == showDateDataGridViewTextBoxColumn.Index) e.Value = st.ShowDate.ToString("dd MMM yyyy");
                if (e.ColumnIndex == showTimeDataGridViewTextBoxColumn.Index) e.Value = st.ShowTime.ToString(@"hh\:mm");
                if (e.ColumnIndex == edit.Index) e.Value = "Edit";
                if (e.ColumnIndex == delete.Index) e.Value = "Delete";
                CultureInfo ci = new CultureInfo("id-ID");

                if (e.ColumnIndex == basePriceDataGridViewTextBoxColumn.Index)
                {
                    decimal value = Convert.ToDecimal(st.BasePrice);
                    e.Value = value.ToString("C", ci);
                }

                if (e.ColumnIndex == premiumSeatPriceDataGridViewTextBoxColumn.Index)
                {
                    decimal value = Convert.ToDecimal(st.PremiumSeatPrice);
                    e.Value = value.ToString("C", ci);
                }

                if (e.ColumnIndex == coupleSeatPriceDataGridViewTextBoxColumn.Index)
                {
                    decimal value = Convert.ToDecimal(st.CoupleSeatPrice);
                    e.Value = value.ToString("C", ci);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current is Showtimes st) 
            {
                st.StudioID = Convert.ToInt32(comboBox2.SelectedValue);
                st.MovieID = Convert.ToInt32(comboBox1.SelectedValue);
                st.ShowDate = dateTimePicker1.Value.Date;
                st.ShowTime = TimeSpan.Parse(maskedTextBox1.Text);

                db.Showtimes.AddOrUpdate(st);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Showtimes st)
            {
                if(e.ColumnIndex == edit.Index)
                {
                    var selectShowTime = db.Showtimes.AsNoTracking().FirstOrDefault(f => f.ShowtimeID == st.ShowtimeID);
                    bindingSource1.DataSource = selectShowTime;
                    comboBox1.SelectedValue = selectShowTime.MovieID;
                    comboBox2.SelectedValue = selectShowTime.StudioID;

                }

                if(e.ColumnIndex == delete.Index)
                {
                    var message = MessageBox.Show("Are you sure to delete this row", "Confirmation", MessageBoxButtons.YesNo);


                    if (message == DialogResult.Yes)
                    {
                        var selectShowTime = db.Showtimes.Find(st.ShowtimeID);
                        db.Showtimes.Remove(selectShowTime);
                        db.SaveChanges();
                        OnLoad (EventArgs.Empty);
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
            dataGridView1.DataSource = db.Showtimes.Where(f => f.Movies.Title.Contains(textBox1.Text)).ToList();
        }
    }
}
