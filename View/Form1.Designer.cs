namespace View
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            BtnPerson = new Button();
            BtnProduct = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(BtnPerson, 1, 1);
            tableLayoutPanel1.Controls.Add(BtnProduct, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(800, 449);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // BtnPerson
            // 
            BtnPerson.BackColor = Color.DarkCyan;
            BtnPerson.Dock = DockStyle.Fill;
            BtnPerson.FlatAppearance.BorderColor = Color.FromArgb(255, 224, 192);
            BtnPerson.FlatAppearance.BorderSize = 20;
            BtnPerson.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            BtnPerson.ForeColor = SystemColors.Info;
            BtnPerson.Location = new Point(243, 116);
            BtnPerson.Margin = new Padding(3, 4, 3, 4);
            BtnPerson.Name = "BtnPerson";
            BtnPerson.Size = new Size(314, 104);
            BtnPerson.TabIndex = 1;
            BtnPerson.Text = "Person";
            BtnPerson.UseVisualStyleBackColor = false;
            BtnPerson.Click += BtnPerson_Click_1;
            // 
            // BtnProduct
            // 
            BtnProduct.BackColor = Color.DarkCyan;
            BtnProduct.Cursor = Cursors.Hand;
            BtnProduct.Dock = DockStyle.Fill;
            BtnProduct.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            BtnProduct.ForeColor = SystemColors.Info;
            BtnProduct.Location = new Point(243, 228);
            BtnProduct.Margin = new Padding(3, 4, 3, 4);
            BtnProduct.Name = "BtnProduct";
            BtnProduct.Size = new Size(314, 104);
            BtnProduct.TabIndex = 2;
            BtnProduct.Text = "Product";
            BtnProduct.UseVisualStyleBackColor = false;
            BtnProduct.Click += BtnProduct_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 449);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Main Form";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button BtnPerson;
        private Button BtnProduct;
    }
}
