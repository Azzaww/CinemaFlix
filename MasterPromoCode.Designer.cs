namespace CinemaFlix
{
    partial class MasterPromoCode
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label descriptionLabel;
            System.Windows.Forms.Label discountPercentageLabel;
            System.Windows.Forms.Label maxDiscountLabel;
            System.Windows.Forms.Label promoCodeLabel;
            System.Windows.Forms.Label validFromLabel;
            System.Windows.Forms.Label validUntilLabel;
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.promoCodesDataGridView = new System.Windows.Forms.DataGridView();
            this.edit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.delete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.descriptionRichTextBox = new System.Windows.Forms.RichTextBox();
            this.discountPercentageNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.maxDiscountNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.promoCodeTextBox = new System.Windows.Forms.TextBox();
            this.validFromDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.validUntilDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.promoCodesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            descriptionLabel = new System.Windows.Forms.Label();
            discountPercentageLabel = new System.Windows.Forms.Label();
            maxDiscountLabel = new System.Windows.Forms.Label();
            promoCodeLabel = new System.Windows.Forms.Label();
            validFromLabel = new System.Windows.Forms.Label();
            validUntilLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.promoCodesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountPercentageNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxDiscountNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.promoCodesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new System.Drawing.Point(375, 298);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new System.Drawing.Size(63, 13);
            descriptionLabel.TabIndex = 12;
            descriptionLabel.Text = "Description:";
            // 
            // discountPercentageLabel
            // 
            discountPercentageLabel.AutoSize = true;
            discountPercentageLabel.Location = new System.Drawing.Point(20, 298);
            discountPercentageLabel.Name = "discountPercentageLabel";
            discountPercentageLabel.Size = new System.Drawing.Size(110, 13);
            discountPercentageLabel.TabIndex = 14;
            discountPercentageLabel.Text = "Discount Percentage:";
            // 
            // maxDiscountLabel
            // 
            maxDiscountLabel.AutoSize = true;
            maxDiscountLabel.Location = new System.Drawing.Point(20, 324);
            maxDiscountLabel.Name = "maxDiscountLabel";
            maxDiscountLabel.Size = new System.Drawing.Size(75, 13);
            maxDiscountLabel.TabIndex = 16;
            maxDiscountLabel.Text = "Max Discount:";
            // 
            // promoCodeLabel
            // 
            promoCodeLabel.AutoSize = true;
            promoCodeLabel.Location = new System.Drawing.Point(20, 353);
            promoCodeLabel.Name = "promoCodeLabel";
            promoCodeLabel.Size = new System.Drawing.Size(68, 13);
            promoCodeLabel.TabIndex = 18;
            promoCodeLabel.Text = "Promo Code:";
            // 
            // validFromLabel
            // 
            validFromLabel.AutoSize = true;
            validFromLabel.Location = new System.Drawing.Point(20, 380);
            validFromLabel.Name = "validFromLabel";
            validFromLabel.Size = new System.Drawing.Size(59, 13);
            validFromLabel.TabIndex = 20;
            validFromLabel.Text = "Valid From:";
            // 
            // validUntilLabel
            // 
            validUntilLabel.AutoSize = true;
            validUntilLabel.Location = new System.Drawing.Point(20, 406);
            validUntilLabel.Name = "validUntilLabel";
            validUntilLabel.Size = new System.Drawing.Size(57, 13);
            validUntilLabel.TabIndex = 22;
            validUntilLabel.Text = "Valid Until:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "All promo code will displayed in here";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(283, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Promo Code Management";
            // 
            // promoCodesDataGridView
            // 
            this.promoCodesDataGridView.AllowUserToAddRows = false;
            this.promoCodesDataGridView.AllowUserToDeleteRows = false;
            this.promoCodesDataGridView.AutoGenerateColumns = false;
            this.promoCodesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.promoCodesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.promoCodesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.edit,
            this.delete});
            this.promoCodesDataGridView.DataSource = this.promoCodesBindingSource;
            this.promoCodesDataGridView.Location = new System.Drawing.Point(17, 67);
            this.promoCodesDataGridView.Name = "promoCodesDataGridView";
            this.promoCodesDataGridView.ReadOnly = true;
            this.promoCodesDataGridView.Size = new System.Drawing.Size(771, 220);
            this.promoCodesDataGridView.TabIndex = 7;
            this.promoCodesDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.promoCodesDataGridView_CellContentClick);
            this.promoCodesDataGridView.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.promoCodesDataGridView_CellFormatting);
            // 
            // edit
            // 
            this.edit.HeaderText = "";
            this.edit.Name = "edit";
            this.edit.ReadOnly = true;
            // 
            // delete
            // 
            this.delete.HeaderText = "";
            this.delete.Name = "delete";
            this.delete.ReadOnly = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(620, 34);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(168, 20);
            this.textBox1.TabIndex = 12;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(560, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 17);
            this.label4.TabIndex = 11;
            this.label4.Text = "Search";
            // 
            // descriptionRichTextBox
            // 
            this.descriptionRichTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSource1, "Description", true));
            this.descriptionRichTextBox.Location = new System.Drawing.Point(491, 295);
            this.descriptionRichTextBox.Name = "descriptionRichTextBox";
            this.descriptionRichTextBox.Size = new System.Drawing.Size(200, 96);
            this.descriptionRichTextBox.TabIndex = 13;
            this.descriptionRichTextBox.Text = "";
            // 
            // discountPercentageNumericUpDown
            // 
            this.discountPercentageNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSource1, "DiscountPercentage", true));
            this.discountPercentageNumericUpDown.Location = new System.Drawing.Point(136, 298);
            this.discountPercentageNumericUpDown.Name = "discountPercentageNumericUpDown";
            this.discountPercentageNumericUpDown.Size = new System.Drawing.Size(200, 20);
            this.discountPercentageNumericUpDown.TabIndex = 15;
            // 
            // maxDiscountNumericUpDown
            // 
            this.maxDiscountNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSource1, "MaxDiscount", true));
            this.maxDiscountNumericUpDown.Increment = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.maxDiscountNumericUpDown.Location = new System.Drawing.Point(136, 324);
            this.maxDiscountNumericUpDown.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
            this.maxDiscountNumericUpDown.Name = "maxDiscountNumericUpDown";
            this.maxDiscountNumericUpDown.Size = new System.Drawing.Size(200, 20);
            this.maxDiscountNumericUpDown.TabIndex = 17;
            // 
            // promoCodeTextBox
            // 
            this.promoCodeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSource1, "PromoCode", true));
            this.promoCodeTextBox.Location = new System.Drawing.Point(136, 350);
            this.promoCodeTextBox.Name = "promoCodeTextBox";
            this.promoCodeTextBox.Size = new System.Drawing.Size(200, 20);
            this.promoCodeTextBox.TabIndex = 19;
            // 
            // validFromDateTimePicker
            // 
            this.validFromDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSource1, "ValidFrom", true));
            this.validFromDateTimePicker.Location = new System.Drawing.Point(136, 376);
            this.validFromDateTimePicker.Name = "validFromDateTimePicker";
            this.validFromDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.validFromDateTimePicker.TabIndex = 21;
            // 
            // validUntilDateTimePicker
            // 
            this.validUntilDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSource1, "ValidUntil", true));
            this.validUntilDateTimePicker.Location = new System.Drawing.Point(136, 402);
            this.validUntilDateTimePicker.Name = "validUntilDateTimePicker";
            this.validUntilDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.validUntilDateTimePicker.TabIndex = 23;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(592, 397);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(81, 32);
            this.button2.TabIndex = 33;
            this.button2.Text = "Cancel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(501, 398);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(81, 32);
            this.button1.TabIndex = 32;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataSource = typeof(CinemaFlix.PromoCodes);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "PromoID";
            this.dataGridViewTextBoxColumn1.HeaderText = "PromoID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "PromoCode";
            this.dataGridViewTextBoxColumn2.HeaderText = "PromoCode";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "DiscountPercentage";
            this.dataGridViewTextBoxColumn3.HeaderText = "DiscountPercentage";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "MaxDiscount";
            this.dataGridViewTextBoxColumn4.HeaderText = "MaxDiscount";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "ValidFrom";
            this.dataGridViewTextBoxColumn5.HeaderText = "ValidFrom";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "ValidUntil";
            this.dataGridViewTextBoxColumn6.HeaderText = "ValidUntil";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Description";
            this.dataGridViewTextBoxColumn7.HeaderText = "Description";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Transactions";
            this.dataGridViewTextBoxColumn8.HeaderText = "Transactions";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Visible = false;
            // 
            // promoCodesBindingSource
            // 
            this.promoCodesBindingSource.DataSource = typeof(CinemaFlix.PromoCodes);
            // 
            // MasterPromoCode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 579);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(descriptionLabel);
            this.Controls.Add(this.descriptionRichTextBox);
            this.Controls.Add(discountPercentageLabel);
            this.Controls.Add(this.discountPercentageNumericUpDown);
            this.Controls.Add(maxDiscountLabel);
            this.Controls.Add(this.maxDiscountNumericUpDown);
            this.Controls.Add(promoCodeLabel);
            this.Controls.Add(this.promoCodeTextBox);
            this.Controls.Add(validFromLabel);
            this.Controls.Add(this.validFromDateTimePicker);
            this.Controls.Add(validUntilLabel);
            this.Controls.Add(this.validUntilDateTimePicker);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.promoCodesDataGridView);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "MasterPromoCode";
            this.Text = "MasterPromoCode";
            this.Load += new System.EventHandler(this.MasterPromoCode_Load);
            ((System.ComponentModel.ISupportInitialize)(this.promoCodesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountPercentageNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxDiscountNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.promoCodesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource promoCodesBindingSource;
        private System.Windows.Forms.DataGridView promoCodesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewButtonColumn edit;
        private System.Windows.Forms.DataGridViewButtonColumn delete;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.RichTextBox descriptionRichTextBox;
        private System.Windows.Forms.NumericUpDown discountPercentageNumericUpDown;
        private System.Windows.Forms.NumericUpDown maxDiscountNumericUpDown;
        private System.Windows.Forms.TextBox promoCodeTextBox;
        private System.Windows.Forms.DateTimePicker validFromDateTimePicker;
        private System.Windows.Forms.DateTimePicker validUntilDateTimePicker;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
    }
}