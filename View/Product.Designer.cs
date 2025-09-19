namespace View
{
    partial class Product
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Product));
            btnSave = new Button();
            btnEdit = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTitle = new TextBox();
            txtUnitPrice = new TextBox();
            txtQuantity = new TextBox();
            dgvProduct = new DataGridView();
            Select = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).BeginInit();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.ForestGreen;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(33, 34);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(129, 67);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Orange;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(181, 34);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(129, 67);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Turquoise;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(329, 34);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(129, 64);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(475, 34);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(129, 67);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Thistle;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(624, 34);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(129, 67);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic);
            label2.Location = new Point(58, 157);
            label2.Name = "label2";
            label2.Size = new Size(40, 19);
            label2.TabIndex = 6;
            label2.Text = "Title";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic);
            label3.Location = new Point(52, 199);
            label3.Name = "label3";
            label3.Size = new Size(77, 19);
            label3.TabIndex = 7;
            label3.Text = "UnitPrice";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic);
            label4.Location = new Point(58, 243);
            label4.Name = "label4";
            label4.Size = new Size(71, 19);
            label4.TabIndex = 8;
            label4.Text = "Quantity";
            // 
            // txtTitle
            // 
            txtTitle.Cursor = Cursors.IBeam;
            txtTitle.Location = new Point(181, 157);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(423, 27);
            txtTitle.TabIndex = 11;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Cursor = Cursors.IBeam;
            txtUnitPrice.Location = new Point(181, 195);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(423, 27);
            txtUnitPrice.TabIndex = 12;
            // 
            // txtQuantity
            // 
            txtQuantity.Cursor = Cursors.IBeam;
            txtQuantity.Location = new Point(181, 235);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(423, 27);
            txtQuantity.TabIndex = 13;
            // 
            // dgvProduct
            // 
            dgvProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduct.Columns.AddRange(new DataGridViewColumn[] { Select });
            dgvProduct.Location = new Point(33, 303);
            dgvProduct.Name = "dgvProduct";
            dgvProduct.RowHeadersWidth = 51;
            dgvProduct.Size = new Size(720, 135);
            dgvProduct.TabIndex = 15;
            // 
            // Select
            // 
            Select.HeaderText = "Select";
            Select.MinimumWidth = 6;
            Select.Name = "Select";
            Select.Width = 125;
            // 
            // Product
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvProduct);
            Controls.Add(txtQuantity);
            Controls.Add(txtUnitPrice);
            Controls.Add(txtTitle);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Product";
            Text = "Product";
            Load += Product_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Button btnEdit;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnBack;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTitle;
        private TextBox txtUnitPrice;
        private TextBox txtQuantity;
        private DataGridView dgvProduct;
        private DataGridViewCheckBoxColumn Select;
    }
}