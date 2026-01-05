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
    public partial class ChangeShowtime : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        private Showtimes selectedShowtime;
        public ChangeShowtime()
        {
            InitializeComponent();
        }

        private void ChangeShowtime_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadStatusList();
            LoadStudioList();

            label4.Visible = false;
            comboBox1.Visible = false;
            panel1.Visible = false;
            button1.Visible = false;
            button2.Visible = false;

        }

        private void showtimesDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (showtimesDataGridView.Rows[e.RowIndex].DataBoundItem is Showtimes st)
            {
                if (e.ColumnIndex == dataGridViewTextBoxColumn10.Index) e.Value = st.Movies.Title;
                if (e.ColumnIndex == dataGridViewTextBoxColumn13.Index)
                {
                    var studio = st.Studios;

                    if (studio != null && studio.Cinemas != null)
                    {
                        e.Value = $"{studio.Cinemas.CinemaName} - {studio.StudioNumber}";
                    }
                    else
                    {
                        e.Value = "-";
                    }
                }

                if (e.ColumnIndex == ChangeStatus.Index) e.Value = "Change Status";
                if (e.ColumnIndex == dataGridViewTextBoxColumn5.Index) e.Value = st.ShowDate.ToString("dd MMM yyyy");
                if (e.ColumnIndex == dataGridViewTextBoxColumn6.Index) e.Value = st.ShowTime.ToString(@"hh\:mm");

                if (e.ColumnIndex == LatestStatus.Index)
                {
                    var lastStatus = st.ShowtimeStatusChanges
                       .OrderByDescending(x => x.ChangeDateTime)
                       .FirstOrDefault();

                    if (lastStatus == null)
                    {
                        e.Value = "On Schedule";
                    }
                    else
                    {
                       
                        if (lastStatus.Status == "Studio Changed")
                        {
                            var newStudio = db.Studios.FirstOrDefault(s => s.StudioID == lastStatus.NewStudioID);

                            if (newStudio != null && newStudio.Cinemas != null)
                                e.Value = $"Studio Changed → {newStudio.Cinemas.CinemaName} - Studio {newStudio.StudioNumber}";
                            else
                                e.Value = "Studio Changed";
                        }
                        else
                        {
                            e.Value = lastStatus.Status;
                        }
                    }

                   
                }
                if (e.ColumnIndex == LastModified.Index)
                {
                    var lastStatus = st.ShowtimeStatusChanges
                       .OrderByDescending(x => x.ChangeDateTime)
                       .FirstOrDefault();

                    if (lastStatus?.ChangeDateTime == null)
                    {
                        e.Value = "-";
                    }
                    else
                    {
                        e.Value = lastStatus.ChangeDateTime.Value.ToString("dd-MM-yyyy HH:mm:ss");
                    }
                }

            }
            
            }

        private void remarksLabel_Click(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            showtimesDataGridView.DataSource = db.Showtimes.ToList();
        }

        private void LoadStatusList()
        {
            comboBox2.Items.Clear();

            comboBox2.Items.Add("On Schedule");
            comboBox2.Items.Add("Cancelled");
            comboBox2.Items.Add("Full");
            comboBox2.Items.Add("Studio Changed");

            comboBox2.SelectedIndex = -1;
        }

        private void LoadStudioList()
        {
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
        }

        private void showtimesDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ChangeStatus.Index)
            {
                selectedShowtime = showtimesDataGridView.Rows[e.RowIndex].DataBoundItem as Showtimes;

                if (selectedShowtime == null)
                {
                    MessageBox.Show("Please select a showtime first.");
                    return;
                }

                comboBox2.SelectedIndex = -1;
                remarksRichTextBox.Clear();
                panel1.Visible = false;

                label4.Visible = true;
                comboBox1.Visible = true;
                button1.Visible = true;
                button2.Visible = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            string status = comboBox1.SelectedItem.ToString();

            if (status == "Studio Changed")
            {
                panel1.Visible = true;
            }
            else
            {
                panel1.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            remarksRichTextBox.Clear();
            panel1.Visible = false;

            button1.Visible = false;
            button2.Visible = false;

            selectedShowtime = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedShowtime == null)
            {
                MessageBox.Show("Please select a showtime first.");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            string status = comboBox1.SelectedItem.ToString();
            int? newStudioID = null;

            if (status == "Studio Changed")
            {
                if (comboBox2.SelectedItem == null)
                {
                    MessageBox.Show("Please select the new studio.");
                    return;
                }

                newStudioID = (int)comboBox2.SelectedValue;
            }

            var change = new ShowtimeStatusChanges
            {
                ShowtimeID = selectedShowtime.ShowtimeID,
                Status = status,
                ChangeDateTime = DateTime.Now,
                NewStudioID = newStudioID,
                Remarks = remarksRichTextBox.Text
            };

            db.ShowtimeStatusChanges.Add(change);

           
            if (status == "Studio Changed" && newStudioID != null)
            {
                selectedShowtime.StudioID = (int)newStudioID;
            }

            db.SaveChanges();

            MessageBox.Show("Status updated successfully!");

            LoadData();

            comboBox1.SelectedIndex = -1;
            remarksRichTextBox.Clear();
            panel1.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            label4.Visible = false;
            comboBox1.Visible = false;
            selectedShowtime = null;
        }
    }
}

