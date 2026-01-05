using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaFlix
{
    public partial class MasterPromoCode : Form
    {
        CinemaFlixEntities db = new CinemaFlixEntities();
        public MasterPromoCode()
        {
            InitializeComponent();
        }

        private void promoCodesDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (promoCodesDataGridView.Rows[e.RowIndex].DataBoundItem is PromoCodes pc)
            {
                if (e.ColumnIndex == edit.Index) e.Value = "Edit";
                if (e.ColumnIndex == delete.Index) e.Value = "Delete";
                if (e.ColumnIndex == dataGridViewTextBoxColumn3.Index) e.Value = $"{pc.DiscountPercentage:0}%";
                if (e.ColumnIndex == dataGridViewTextBoxColumn4.Index)
                {
                    CultureInfo ci = new CultureInfo("id-ID");
                    e.Value = pc.MaxDiscount.ToString("C", ci);
                }
                if (e.ColumnIndex == dataGridViewTextBoxColumn5.Index) e.Value = pc.ValidFrom.ToString("dd MMM yyyy");
                if (e.ColumnIndex == dataGridViewTextBoxColumn6.Index) e.Value = pc.ValidUntil.ToString("dd MMM yyyy");
            }
        }

        private void MasterPromoCode_Load(object sender, EventArgs e)
        {
            promoCodesDataGridView.DataSource = db.PromoCodes.ToList();
            bindingSource1.AddNew();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string promo = promoCodeTextBox.Text.ToUpper();

            if (string.IsNullOrEmpty(promo))
            {
                MessageBox.Show("Promo code is required!");
                return;
            }

            promoCodeTextBox.Text = promo;

           
            if (discountPercentageNumericUpDown.Value < 1 || discountPercentageNumericUpDown.Value > 100)
            {
                MessageBox.Show("Discount percentage must be between 1 and 100.");
                return;
            }

           
            if (maxDiscountNumericUpDown.Value < 1)
            {
                MessageBox.Show("Max discount must be at least 1.");
                return;
            }

           
            if (validUntilDateTimePicker.Value.Date < validFromDateTimePicker.Value.Date)
            {
                MessageBox.Show("Valid Until must be greater than or equal to Valid From.");
                return;
            }


            if (bindingSource1.Current is PromoCodes pc)
            {
                pc.PromoCode = promo;

                db.PromoCodes.AddOrUpdate(pc);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);
            }
        }

        private void promoCodesDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (promoCodesDataGridView.Rows[e.RowIndex].DataBoundItem is PromoCodes pc)
            {
                if (e.ColumnIndex == edit.Index)
                {
                    var selectPromo = db.PromoCodes.AsNoTracking().FirstOrDefault(f => f.PromoID == pc.PromoID);
                    bindingSource1.DataSource = selectPromo;
                }

                if (e.ColumnIndex == delete.Index)
                {
                    var message = MessageBox.Show("Are you sure to delete this row", "Confirmation", MessageBoxButtons.YesNo);
                    if (message == DialogResult.Yes)
                    {
                        var selectPromo = db.PromoCodes.Find(pc.PromoID);

                        db.PromoCodes.Remove(selectPromo);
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
            promoCodesDataGridView.DataSource = db.PromoCodes.Where(f => f.PromoCode.Contains(textBox1.Text)).ToList();
        }
    }
}
