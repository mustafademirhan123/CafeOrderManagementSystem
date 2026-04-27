namespace CafeOrderManagementSystem
{
    public partial class MainForm : Form
    {
        private Button btnProducts;
        private Button btnCustomers;
        private Button btnOrders;
        private Label lblTitle;

        public MainForm()
        {
            InitializeComponent();
            DesignMainForm();
        }

        private void DesignMainForm()
        {
            this.Text = "Cafe Order Management System";
            this.Width = 500;
            this.Height = 350;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label();
            lblTitle.Text = "Cafe Order Management System";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.Width = 400;
            lblTitle.Height = 40;
            lblTitle.Left = 50;
            lblTitle.Top = 30;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            btnProducts = new Button();
            btnProducts.Text = "Product Management";
            btnProducts.Width = 220;
            btnProducts.Height = 40;
            btnProducts.Left = 140;
            btnProducts.Top = 100;
            btnProducts.Click += BtnProducts_Click;

            btnCustomers = new Button();
            btnCustomers.Text = "Customer Management";
            btnCustomers.Width = 220;
            btnCustomers.Height = 40;
            btnCustomers.Left = 140;
            btnCustomers.Top = 160;
            btnCustomers.Click += BtnCustomers_Click;

            btnOrders = new Button();
            btnOrders.Text = "Order Management";
            btnOrders.Width = 220;
            btnOrders.Height = 40;
            btnOrders.Left = 140;
            btnOrders.Top = 220;
            btnOrders.Click += BtnOrders_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnProducts);
            this.Controls.Add(btnCustomers);
            this.Controls.Add(btnOrders);
        }

        private void BtnProducts_Click(object? sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
        }

        private void BtnCustomers_Click(object? sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm();
            customerForm.ShowDialog();
        }

        private void BtnOrders_Click(object? sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm();
            orderForm.ShowDialog();
        }
    }
}