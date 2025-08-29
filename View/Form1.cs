namespace View
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnPerson_Click_1(object sender, EventArgs e)
        {
            var person = new Person();
            person.ShowDialog();
            this.Close();
        }

        private void BtnProduct_Click_1(object sender, EventArgs e)
        {
            var Product = new Product();
            Product.ShowDialog();
            this.Close();

        }
    }
}
