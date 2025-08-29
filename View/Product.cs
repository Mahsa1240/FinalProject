using ApplicationService;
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

        #region [-Refresh-]
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvProduct.DataSource = _productService.GetAll();
            MessageBox.Show("Done :)");

        }

        #endregion

        #region [-Save-]
        private void btnSave_Click(object sender, EventArgs e)
        {
            var postProductDto = new PostProductDto();
            {
                postProductDto.Title = txtTitle.Text;
                postProductDto.UnitPrice = int.Parse(txtUnitPrice.Text);
                postProductDto.Quantity = int.Parse(txtQuantity.Text);

            }
            _productService.post(postProductDto);
            MessageBox.Show("Insertion is Done ;)");
            dgvProduct.DataSource = _productService.GetAll();
            txtTitle.Clear();
            txtUnitPrice.Clear();
            txtQuantity.Clear();


        }

        #endregion    }

        #region [-Edit-]
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow != null)
            {
                var id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["Id"].Value);
                var putProductDto = new PutProductDto();
                {
                    putProductDto.Id = id;
                    putProductDto.Title = txtTitle.Text;
                    putProductDto.UnitPrice = int.Parse(txtUnitPrice.Text);
                    putProductDto.Quantity = int.Parse(txtQuantity.Text);
                }

                _productService.put(putProductDto);
                MessageBox.Show("Update is Done:)");
                dgvProduct.DataSource = _productService.GetAll();
                txtTitle.Clear();
                txtUnitPrice.Clear();
                txtQuantity.Clear();
            }
            else
            {
                MessageBox.Show("Please select a row to Edit! ");
            }
        }

        #endregion

        #region [-Delete-]
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow != null)
            {
                var id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["Id"].Value);
                _productService.Delete(id);
                MessageBox.Show("Deleted is Done :)");
                dgvProduct.DataSource = _productService.GetAll();
            }
            else
            {
                MessageBox.Show("Please Select a Row to delete!");
            }

        }

        #endregion

        private void Product_Load(object sender, EventArgs e)
        {

        }
    }
}
