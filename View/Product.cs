using ApplicationService;
using ApplicationService.Dtos.PersonDtos;
using ApplicationService.Dtos.ProductDtos;


namespace View
{
    public partial class Product : Form
    {
        private readonly ProductApplicationService _productService;
        private readonly PostProductDto postProductDto;



        public Product()
        {
            InitializeComponent();
            _productService = new ProductApplicationService();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var Form1 = new Form1();
            this.Hide();
            Form1.ShowDialog();
        }

        #region [-Load-]
        private void Product_Load(object sender, EventArgs e)
        {
            // وصل کردن رویدادها
            dgvProduct.CurrentCellDirtyStateChanged += dgvProduct_CurrentCellDirtyStateChanged;
            dgvProduct.CellValueChanged += dgvProduct_CellValueChanged;

        }

        #endregion

        #region [-Refresh-]
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvProduct.DataSource = _productService.GetAll();
            MessageBox.Show("Data Refreshed");

        }

        #endregion

        #region [-Save-]
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtUnitPrice.Text))
            {
                MessageBox.Show("Please Fill up All Fields");
            }
            else
            {
                // بررسی معتبر بودن UnitPrice
                if (!decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice) || unitPrice <= 0)
                {
                    MessageBox.Show("Unit Price must be a positive number.");
                    txtUnitPrice.Focus();
                    return;
                }

                // بررسی معتبر بودن Quantity
                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Quantity must be a positive integer.");
                    txtQuantity.Focus();
                    return;
                }
                var postProductDto = new PostProductDto();
                {
                    postProductDto.Title = txtTitle.Text;
                    postProductDto.UnitPrice = int.Parse(txtUnitPrice.Text);
                    postProductDto.Quantity = int.Parse(txtQuantity.Text);

                }
                _productService.post(postProductDto);
                MessageBox.Show("Saved successfully!");
                dgvProduct.DataSource = _productService.GetAll();
                txtTitle.Clear();
                txtUnitPrice.Clear();
                txtQuantity.Clear();


            }
        }

        #endregion

        #region [-Edit-]
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow != null)
            {
                var id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["Id"].Value);
                if (string.IsNullOrWhiteSpace(txtTitle.Text) &&
                    string.IsNullOrWhiteSpace(txtQuantity.Text) &&
                    string.IsNullOrWhiteSpace(txtUnitPrice.Text))
                {
                    MessageBox.Show("please select a row");
                }

                else
                {
                    // بررسی معتبر بودن Title

                    if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                        string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                         string.IsNullOrWhiteSpace(txtUnitPrice.Text))
                    {
                        MessageBox.Show("Please Fill up All Fields");
                        txtTitle.Focus();
                        return;
                    }
                    {

                        // بررسی معتبر بودن UnitPrice
                        if (!decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice) || unitPrice <= 0)
                        {
                            MessageBox.Show("Unit Price must be a positive number.");
                            txtUnitPrice.Focus();
                            return;
                        }

                        // بررسی معتبر بودن Quantity
                        if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                        {
                            MessageBox.Show("Quantity must be a positive integer.");
                            txtQuantity.Focus();
                            return;
                        }

                        var putProductDto = new PutProductDto();
                        {
                            putProductDto.Id = id;
                            putProductDto.Title = txtTitle.Text;
                            putProductDto.UnitPrice = int.Parse(txtUnitPrice.Text);
                            putProductDto.Quantity = int.Parse(txtQuantity.Text);
                        }

                        _productService.put(putProductDto);
                        MessageBox.Show("The record has been updated successfully.");
                        dgvProduct.DataSource = _productService.GetAll();
                        txtTitle.Clear();
                        txtUnitPrice.Clear();
                        txtQuantity.Clear();
                    }
                }
            }
        }
          
            



        

        #endregion

        #region [-Delete-]
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtUnitPrice.Text))
            {
                MessageBox.Show("please Select a row");
            }
            else
            {
                foreach (DataGridViewRow row in dgvProduct.Rows)
                {
                    if (row.Cells["Select"].Value != null && Convert.ToBoolean(row.Cells["Select"].Value) == true)
                    {
                        int id = Convert.ToInt32(row.Cells["Id"].Value);
                        _productService.Delete(id);
                    }
                }
                MessageBox.Show("Deleted successfully!");
                dgvProduct.DataSource = _productService.GetAll();
                txtTitle.Clear();
                txtQuantity.Clear();
                txtUnitPrice.Clear();
            }
        }

        #endregion

        #region [-CheckBox-]
        private void dgvProduct_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvProduct.IsCurrentCellDirty && dgvProduct.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvProduct.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvProduct_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvProduct.Columns["Select"].Index)
            {
                bool isChecked = Convert.ToBoolean(dgvProduct.Rows[e.RowIndex].Cells["Select"].Value);

                if (isChecked)
                {
                    // برداشتن تیک از همه‌ی ردیف‌های دیگر
                    //foreach (DataGridViewRow row in dgvPerson.Rows)
                    //{
                    //    if (row.Index != e.RowIndex)
                    //    {
                    //        row.Cells["Select"].Value = false;
                    //    }
                    //}

                    string id = dgvProduct.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
                    string title = dgvProduct.Rows[e.RowIndex].Cells["Title"].Value?.ToString();
                    string quantity = dgvProduct.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString();
                    string unitPrice = dgvProduct.Rows[e.RowIndex].Cells["UnitPrice"].Value?.ToString();

                    txtTitle.Text = title;
                    txtQuantity.Text = quantity;
                    txtUnitPrice.Text = unitPrice;
                }
                else
                {
                    txtTitle.Clear();
                    txtQuantity.Clear();
                    txtUnitPrice.Clear();
                }
            }
            #endregion

        }
    }
}

