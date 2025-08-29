using ApplicationService;
using ApplicationService.Dtos.PersonDtos;


namespace View
{
    public partial class Person : Form
    {
        private const string V = "Id";
        private readonly PersonApplicationService _personService;
        public Person()
        {
            InitializeComponent();
            _personService = new PersonApplicationService();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Person_Load(object sender, EventArgs e)
        {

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
            dgvPerson.DataSource = _personService.GetAll();
            MessageBox.Show("Done :)");

        }

        #endregion

        #region [-Save-]
        private void btnSave_Click(object sender, EventArgs e)
        {
            var postPersonDto = new PostPersonDto();
            {
                postPersonDto.FirstName = txtFirstName.Text;
                postPersonDto.LastName = txtLastName.Text;
            }
            _personService.post(postPersonDto);
            MessageBox.Show("Insertion is Done ;)");
            dgvPerson.DataSource = _personService.GetAll();
            txtFirstName.Clear();
            txtLastName.Clear();
        }

        #endregion

        #region [-Edit-]
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPerson.CurrentRow != null)
            {
                var id = Convert.ToInt32(dgvPerson.CurrentRow.Cells["Id"].Value);
                var putPersonDto = new PutPersonDto();
                {
                    putPersonDto.Id = id;
                    putPersonDto.FirstName = txtFirstName.Text;
                    putPersonDto.LastName = txtLastName.Text;
                }

                _personService.put(putPersonDto);
                MessageBox.Show("Update is Done:)");
                dgvPerson.DataSource = _personService.GetAll();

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
            if (dgvPerson.CurrentRow != null)
            {
                var id = Convert.ToInt32(dgvPerson.CurrentRow.Cells["Id"].Value);
                _personService.Delete(id);
                MessageBox.Show("Deleted is Done :)");
                dgvPerson.DataSource = _personService.GetAll();
            }
            else
            {
                MessageBox.Show("Please Select a Row to delete!");
            }
        }

        #endregion

    }
}

