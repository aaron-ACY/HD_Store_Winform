using System;
using System.Windows.Forms;

namespace shoplo
{
    public partial class Sale : Form
    {
        public Sale(string role)
        {
            InitializeComponent();

            UC_Home1.SetGreeting(role);

            // Ẩn tất cả các UC khác
            uC_CustomerManagement1.Hide();
            UC_ProductManagement1.Hide();

            // Hiển thị UC_Home mặc định khi mở form
            UC_Home1.Show();

            // Gắn sự kiện mở form NewProduct từ UC_ProductManagement
            UC_ProductManagement1.AddProductClicked += OpenNewProductForm;
        }

        private void Sale_Load(object sender, EventArgs e)
        {
            RefreshAllTables();
        }

        private void RefreshAllTables()
        {
            uC_CustomerManagement1.RefreshData();
            UC_ProductManagement1.RefreshData();

            // Nếu UC_Home có phương thức làm mới dữ liệu
            // UC_Home1.RefreshData();
        }

        private void btn_product_management_Click(object sender, EventArgs e)
        {
            UC_ProductManagement1.Show();
            uC_CustomerManagement1.Hide();
            UC_Home1.Hide();
            RefreshAllTables();
        }

        private void btn_customer_Click(object sender, EventArgs e)
        {
            UC_ProductManagement1.Hide();
            uC_CustomerManagement1.Show();
            UC_Home1.Hide();
            RefreshAllTables();
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            UC_Home1.Show();
            UC_ProductManagement1.Hide();
            uC_CustomerManagement1.Hide();
        }

        private void btn_Logout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.Show();
        }

        // ✅ Gọi từ sự kiện Add trong UC
        private void OpenNewProductForm(object sender, EventArgs e)
        {
            NewProduct newProduct = new NewProduct(this);
            newProduct.Show();
            this.Hide();
        }
    }
}
