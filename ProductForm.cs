using CafeOrderManagementSystem.Data;
using CafeOrderManagementSystem.Models;

namespace CafeOrderManagementSystem
{
    public partial class ProductForm : Form
    {
        private TextBox txtProductName;
        private TextBox txtPrice;
        private Button btnSave;
        private DataGridView dgvProducts;
        private Label lblProductName;
        private Label lblPrice;

        public ProductForm()
        {
            InitializeComponent();
            DesignProductForm();
            LoadProducts();
        }

        private void DesignProductForm()
        {
            this.Text = "Product Management";
            this.Width = 650;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblProductName = new Label();
            lblProductName.Text = "Product Name:";
            lblProductName.Left = 30;
            lblProductName.Top = 30;
            lblProductName.Width = 120;

            txtProductName = new TextBox();
            txtProductName.Left = 160;
            txtProductName.Top = 30;
            txtProductName.Width = 200;

            lblPrice = new Label();
            lblPrice.Text = "Price:";
            lblPrice.Left = 30;
            lblPrice.Top = 70;
            lblPrice.Width = 120;

            txtPrice = new TextBox();
            txtPrice.Left = 160;
            txtPrice.Top = 70;
            txtPrice.Width = 200;

            btnSave = new Button();
            btnSave.Text = "Save Product";
            btnSave.Left = 160;
            btnSave.Top = 110;
            btnSave.Width = 200;
            btnSave.Height = 35;
            btnSave.Click += BtnSave_Click;

            dgvProducts = new DataGridView();
            dgvProducts.Left = 30;
            dgvProducts.Top = 170;
            dgvProducts.Width = 570;
            dgvProducts.Height = 220;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(lblProductName);
            this.Controls.Add(txtProductName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtPrice);
            this.Controls.Add(btnSave);
            this.Controls.Add(dgvProducts);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter product name.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            Product product = new Product
            {
                ProductName = txtProductName.Text,
                Price = price
            };

            using (var db = new AppDbContext())
            {
                db.Products.Add(product);
                db.SaveChanges();
            }

            MessageBox.Show("Product saved successfully.");

            txtProductName.Clear();
            txtPrice.Clear();

            LoadProducts();
        }

        private void LoadProducts()
        {
            using (var db = new AppDbContext())
            {
                dgvProducts.DataSource = db.Products.ToList();
            }
        }
    }
}