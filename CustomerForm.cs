using CafeOrderManagementSystem.Data;
using CafeOrderManagementSystem.Models;

namespace CafeOrderManagementSystem
{
    public partial class CustomerForm : Form
    {
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private Button btnSave;
        private DataGridView dgvCustomers;
        private Label lblCustomerName;
        private Label lblPhoneNumber;

        public CustomerForm()
        {
            InitializeComponent();
            DesignCustomerForm();
            LoadCustomers();
        }

        private void DesignCustomerForm()
        {
            this.Text = "Customer Management";
            this.Width = 650;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblCustomerName = new Label();
            lblCustomerName.Text = "Customer Name:";
            lblCustomerName.Left = 30;
            lblCustomerName.Top = 30;
            lblCustomerName.Width = 120;

            txtCustomerName = new TextBox();
            txtCustomerName.Left = 160;
            txtCustomerName.Top = 30;
            txtCustomerName.Width = 200;

            lblPhoneNumber = new Label();
            lblPhoneNumber.Text = "Phone Number:";
            lblPhoneNumber.Left = 30;
            lblPhoneNumber.Top = 70;
            lblPhoneNumber.Width = 120;

            txtPhoneNumber = new TextBox();
            txtPhoneNumber.Left = 160;
            txtPhoneNumber.Top = 70;
            txtPhoneNumber.Width = 200;

            btnSave = new Button();
            btnSave.Text = "Save Customer";
            btnSave.Left = 160;
            btnSave.Top = 110;
            btnSave.Width = 200;
            btnSave.Height = 35;
            btnSave.Click += BtnSave_Click;

            dgvCustomers = new DataGridView();
            dgvCustomers.Left = 30;
            dgvCustomers.Top = 170;
            dgvCustomers.Width = 570;
            dgvCustomers.Height = 220;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(lblCustomerName);
            this.Controls.Add(txtCustomerName);
            this.Controls.Add(lblPhoneNumber);
            this.Controls.Add(txtPhoneNumber);
            this.Controls.Add(btnSave);
            this.Controls.Add(dgvCustomers);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter customer name.");
                return;
            }

            Customer customer = new Customer
            {
                CustomerName = txtCustomerName.Text,
                PhoneNumber = txtPhoneNumber.Text
            };

            using (var db = new AppDbContext())
            {
                db.Customers.Add(customer);
                db.SaveChanges();
            }

            MessageBox.Show("Customer saved successfully.");

            txtCustomerName.Clear();
            txtPhoneNumber.Clear();

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using (var db = new AppDbContext())
            {
                dgvCustomers.DataSource = db.Customers.ToList();
            }
        }
    }
}