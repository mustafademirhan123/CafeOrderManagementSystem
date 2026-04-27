using CafeOrderManagementSystem.Data;
using CafeOrderManagementSystem.Models;
using CafeOrderManagementSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace CafeOrderManagementSystem
{
    public partial class OrderForm : Form
    {
        private ComboBox cmbCustomers;
        private ComboBox cmbProducts;
        private TextBox txtQuantity;
        private Button btnSaveOrder;
        private DataGridView dgvOrders;

        private Label lblCustomer;
        private Label lblProduct;
        private Label lblQuantity;

        private OrderService orderService = new OrderService();

        public OrderForm()
        {
            InitializeComponent();
            DesignOrderForm();
            LoadCustomers();
            LoadProducts();
            LoadOrders();
        }

        private void DesignOrderForm()
        {
            this.Text = "Order Management";
            this.Width = 800;
            this.Height = 500;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblCustomer = new Label();
            lblCustomer.Text = "Customer:";
            lblCustomer.Left = 30;
            lblCustomer.Top = 30;
            lblCustomer.Width = 120;

            cmbCustomers = new ComboBox();
            cmbCustomers.Left = 160;
            cmbCustomers.Top = 30;
            cmbCustomers.Width = 220;
            cmbCustomers.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProduct = new Label();
            lblProduct.Text = "Product:";
            lblProduct.Left = 30;
            lblProduct.Top = 70;
            lblProduct.Width = 120;

            cmbProducts = new ComboBox();
            cmbProducts.Left = 160;
            cmbProducts.Top = 70;
            cmbProducts.Width = 220;
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDownList;

            lblQuantity = new Label();
            lblQuantity.Text = "Quantity:";
            lblQuantity.Left = 30;
            lblQuantity.Top = 110;
            lblQuantity.Width = 120;

            txtQuantity = new TextBox();
            txtQuantity.Left = 160;
            txtQuantity.Top = 110;
            txtQuantity.Width = 220;

            btnSaveOrder = new Button();
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.Left = 160;
            btnSaveOrder.Top = 155;
            btnSaveOrder.Width = 220;
            btnSaveOrder.Height = 35;
            btnSaveOrder.Click += BtnSaveOrder_Click;

            dgvOrders = new DataGridView();
            dgvOrders.Left = 30;
            dgvOrders.Top = 220;
            dgvOrders.Width = 720;
            dgvOrders.Height = 200;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(lblCustomer);
            this.Controls.Add(cmbCustomers);
            this.Controls.Add(lblProduct);
            this.Controls.Add(cmbProducts);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(txtQuantity);
            this.Controls.Add(btnSaveOrder);
            this.Controls.Add(dgvOrders);
        }

        private void LoadCustomers()
        {
            using (var db = new AppDbContext())
            {
                cmbCustomers.DataSource = db.Customers.ToList();
                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerId";
            }
        }

        private void LoadProducts()
        {
            using (var db = new AppDbContext())
            {
                List<Product> products = db.Products.ToList();

                cmbProducts.DataSource = products;
                cmbProducts.DisplayMember = "ProductName";
                cmbProducts.ValueMember = "ProductId";
            }
        }

        private void BtnSaveOrder_Click(object? sender, EventArgs e)
        {
            if (cmbCustomers.SelectedValue == null || cmbProducts.SelectedValue == null)
            {
                MessageBox.Show("Please select customer and product.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            int customerId = Convert.ToInt32(cmbCustomers.SelectedValue);
            int productId = Convert.ToInt32(cmbProducts.SelectedValue);

            if (!orderService.IsValidOrder(customerId, productId, quantity))
            {
                MessageBox.Show("Order information is not valid.");
                return;
            }

            using (var db = new AppDbContext())
            {
                Product? selectedProduct = db.Products.FirstOrDefault(p => p.ProductId == productId);

                if (selectedProduct == null)
                {
                    MessageBox.Show("Selected product was not found.");
                    return;
                }

                decimal totalPrice = orderService.CalculateTotalPrice(selectedProduct.Price, quantity);

                Order order = new Order
                {
                    CustomerId = customerId,
                    ProductId = productId,
                    Quantity = quantity,
                    TotalPrice = totalPrice,
                    OrderDate = DateTime.Now
                };

                db.Orders.Add(order);
                db.SaveChanges();
            }

            MessageBox.Show("Order saved successfully.");

            txtQuantity.Clear();
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var db = new AppDbContext())
            {
                var orders = db.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.Product)
                    .Select(o => new
                    {
                        o.OrderId,
                        Customer = o.Customer != null ? o.Customer.CustomerName : "",
                        Product = o.Product != null ? o.Product.ProductName : "",
                        o.Quantity,
                        o.TotalPrice,
                        o.OrderDate
                    })
                    .ToList();

                dgvOrders.DataSource = orders;
            }
        }
    }
}