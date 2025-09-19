namespace View
{
    partial class Person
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Person));
            btnSave = new Button();
            btnEdit = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            label1 = new Label();
            label2 = new Label();
            dgvPerson = new DataGridView();
            Select = new DataGridViewCheckBoxColumn();
            txtFirstName = new TextBox();
            label5 = new Label();
            txtLastName = new TextBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPerson).BeginInit();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.ForestGreen;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(42, 37);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(131, 68);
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
            btnEdit.Location = new Point(181, 37);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(134, 68);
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
            btnRefresh.Location = new Point(327, 37);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(136, 68);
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
            btnDelete.Location = new Point(472, 37);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 68);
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
            btnBack.Location = new Point(622, 37);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(145, 68);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(48, 170);
            label1.Name = "label1";
            label1.Size = new Size(91, 19);
            label1.TabIndex = 5;
            label1.Text = "First name:";
            //label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(52, 223);
            label2.Name = "label2";
            label2.Size = new Size(87, 19);
            label2.TabIndex = 6;
            label2.Text = "Last name:";
            // 
            // dgvPerson
            // 
            dgvPerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerson.Columns.AddRange(new DataGridViewColumn[] { Select });
            dgvPerson.Location = new Point(42, 275);
            dgvPerson.Name = "dgvPerson";
            dgvPerson.RowHeadersWidth = 51;
            dgvPerson.Size = new Size(725, 146);
            dgvPerson.TabIndex = 9;
            dgvPerson.CurrentCellDirtyStateChanged += Person_Load;
            // 
            // Select
            // 
            Select.HeaderText = "Select";
            Select.MinimumWidth = 6;
            Select.Name = "Select";
            Select.Width = 125;
            // 
            // txtFirstName
            // 
            txtFirstName.Cursor = Cursors.IBeam;
            txtFirstName.Location = new Point(181, 169);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(431, 27);
            txtFirstName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(81, 226);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 12;
            label5.Text = "Last name";
            // 
            // txtLastName
            // 
            txtLastName.Cursor = Cursors.IBeam;
            txtLastName.Location = new Point(181, 226);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(431, 27);
            txtLastName.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(76, 169);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 11;
            label4.Text = "First name";
            // 
            // Person
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnEdit);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label4);
            Controls.Add(btnSave);
            Controls.Add(label5);
            Controls.Add(dgvPerson);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Person";
            Text = "Person";
            Load += Person_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPerson).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Button btnEdit;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnBack;
        private Label label1;
        private Label label2;
        private DataGridView dgvPerson;
        private TextBox txtFirstName;
        private Label label5;
        private TextBox txtLastName;
        private Label label4;
        private DataGridViewCheckBoxColumn Select;
    }
}