using ApplicationService;
using ApplicationService.Dtos.PersonDtos;
using System.ComponentModel;
using System.Drawing.Text;
using System.Security.Authentication.ExtendedProtection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace View
{
    public partial class Person : Form
    {
        private const string V = "Id";
        private readonly PersonApplicationService _personService;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object CurrentRow { get; private set; }

        public Person()
        {
            InitializeComponent();
            _personService = new PersonApplicationService();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var Form1 = new Form1();
            this.Hide();
            Form1.ShowDialog();

        }
        #region [-Load-]
        private void Person_Load(object sender, EventArgs e)
        {

            // وصل کردن رویدادها
            dgvPerson.CurrentCellDirtyStateChanged += dgvPerson_CurrentCellDirtyStateChanged;
            dgvPerson.CellValueChanged += dgvPerson_CellValueChanged;

        }

        #endregion

        #region [-Refresh-]
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvPerson.DataSource = _personService.GetAll();
            MessageBox.Show("Data Refreshed");

        }

        #endregion

        #region [-Save-]
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please Fill up All Fields");
            } 
            else
            {
                var postPersonDto = new PostPersonDto();
                {
                    postPersonDto.FirstName = txtFirstName.Text;
                    postPersonDto.LastName = txtLastName.Text;
                }
                _personService.post(postPersonDto);
                MessageBox.Show("Saved successfully!");
                dgvPerson.DataSource = _personService.GetAll();
                txtFirstName.Clear();
                txtLastName.Clear();

            }
        }

        #endregion

        #region [-Edit-]
        private void btnEdit_Click(object sender, EventArgs e)
        {

            if (dgvPerson.CurrentRow != null)
            {
                var id = Convert.ToInt32(dgvPerson.CurrentRow.Cells["Id"].Value);
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) &&
                    string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("please select a row");
                }

                else
                {
                    // بررسی معتبر بودن FirstName و LastName

                    if (string.IsNullOrEmpty(txtFirstName.Text) ||
                        string.IsNullOrEmpty(txtLastName.Text))
                    {
                        MessageBox.Show("Please Fill up All Fields");
                        txtFirstName.Focus();
                        txtLastName.Focus();
                        return;
                    }
                    var putPersonDto = new PutPersonDto();
                    {
                        putPersonDto.Id = id;
                        putPersonDto.FirstName = txtFirstName.Text;
                        putPersonDto.LastName = txtLastName.Text;
                    }
                        _personService.put(putPersonDto);
                        MessageBox.Show("The record has been updated successfully.");
                        dgvPerson.DataSource = _personService.GetAll();
                        txtFirstName.Clear();
                        txtLastName.Clear();
                    }
                }
            }
            
        #endregion

        #region [-Delete-]
        private void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvPerson.Rows)
            {
                if (row.Cells["Select"].Value != null && Convert.ToBoolean(row.Cells["Select"].Value) == true)
                {
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    _personService.Delete(id);
                }
            }
            MessageBox.Show("Deleted successfully!");
            dgvPerson.DataSource = _personService.GetAll();
            txtFirstName.Clear();
            txtLastName.Clear();


        }

        #endregion

        #region [-CheckBox-]
        private void dgvPerson_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPerson.IsCurrentCellDirty && dgvPerson.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvPerson.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvPerson_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvPerson.Columns["Select"].Index)
            {
                bool isChecked = Convert.ToBoolean(dgvPerson.Rows[e.RowIndex].Cells["Select"].Value);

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

                    string id = dgvPerson.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
                    string firstName = dgvPerson.Rows[e.RowIndex].Cells["FirstName"].Value?.ToString();
                    string lastName = dgvPerson.Rows[e.RowIndex].Cells["LastName"].Value?.ToString();

                    txtFirstName.Text = firstName;
                    txtLastName.Text = lastName;
                }
                else
                {
                    txtFirstName.Clear();
                    txtLastName.Clear();
                }
            } 
            #endregion
        }
    }
}


