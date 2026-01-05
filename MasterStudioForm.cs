using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaFlix
{
    public partial class MasterStudioForm : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public MasterStudioForm()
        {
            InitializeComponent();
        }

        private void MasterStudioForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Studios.OrderBy(s => s.Cinemas.CinemaName)
        .ThenBy(s => s.StudioNumber)
        .ToList();

            cinemasBindingSource.DataSource = db.Cinemas.ToList();
            bindingSource1.AddNew();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Studios s)
            {
                if (e.ColumnIndex == cinemasDataGridViewTextBoxColumn.Index) e.Value = s.Cinemas.CinemaName;
                if (e.ColumnIndex == edit.Index) e.Value = "Edit";
                if (e.ColumnIndex == delete.Index) e.Value = "Delete";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (numericUpDown1.Value == -1 || numericUpDown2.Value == -1 || numericUpDown3.Value == -1 ||
                string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Studio data is required!");
                return;
            }

            if (bindingSource1.Current is  Studios s)
            {
                s.CinemaID = Convert.ToInt32(comboBox1.SelectedValue);
              
                db.Studios.AddOrUpdate(s);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is  Studios s)
            {
                if (e.ColumnIndex == edit.Index)
                {
                    var selectStudio = db.Studios.AsNoTracking().FirstOrDefault(f => f.StudioID == s.StudioID);
                    bindingSource1.DataSource = selectStudio;
                    comboBox1.SelectedValue = selectStudio.CinemaID;

                }

                if (e.ColumnIndex == delete.Index)
                {
                    var message = MessageBox.Show("Are you sure to delete this row", "Confirmation", MessageBoxButtons.YesNo);
                    if (message == DialogResult.Yes)
                    {
                        var selectStudio = db.Studios.Find(s.StudioID);

                        db.Studios.Remove(selectStudio);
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
            dataGridView1.DataSource = db.Studios
        .Where(s => s.StudioType.Contains(textBox1.Text))
        .OrderBy(s => s.Cinemas.CinemaName)
        .ThenBy(s => s.StudioNumber)
        .ToList();
        }
    }
}
