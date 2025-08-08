using System;
using System.Windows.Forms;

namespace shoplo
{
    public partial class ADForm : Form
    {
        public ADForm(string role)
        {
            InitializeComponent();

            UC_home.SetGreeting(role);

            // Ẩn tất cả các UserControl khác
            UC_ProductManagement1.Hide();
            UC_CustomerManagement1.Hide();
            UC_Sta.Hide();
            UC_Employee.Hide();

            // Hiển thị UC_Home mặc định khi chạy chương trình
            UC_home.Show();

            // Gắn sự kiện mở form NewProduct từ UC_ProductManagement
            UC_ProductManagement1.AddProductClicked += OpenNewProductForm;
        }

        private void ADForm_Load(object sender, EventArgs e)
        {
            RefreshAllTables();
        }

        private void RefreshAllTables()
        {
            UC_Employee.RefreshData();
            UC_CustomerManagement1.RefreshData();
            UC_ProductManagement1.RefreshData();

            // Nếu UC_Home cần làm mới, thêm vào đây
            // UC_Home1.RefreshData();
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            UC_home.Show();
            UC_Employee.Hide();
            UC_CustomerManagement1.Hide();
            UC_ProductManagement1.Hide();
            UC_Sta.Hide();
        }

        private void btn_customer_management_Click(object sender, EventArgs e)
        {
            UC_Employee.Hide();
            UC_CustomerManagement1.Show();
            UC_ProductManagement1.Hide();
            UC_Sta.Hide();
            UC_home.Hide();
            RefreshAllTables();
        }

        private void btn_product_management_Click(object sender, EventArgs e)
        {
            UC_Employee.Hide();
            UC_ProductManagement1.Show();
            UC_CustomerManagement1.Hide();
            UC_Sta.Hide();
            UC_home.Hide();
            RefreshAllTables();
        }

        private void btn_statistics_Click(object sender, EventArgs e)
        {
            UC_ProductManagement1.Hide();
            UC_Employee.Hide();
            UC_CustomerManagement1.Hide();
            UC_Sta.Show();
            UC_home.Hide();
            RefreshAllTables();
        }

        private void btn_emp_Click(object sender, EventArgs e)
        {
            UC_Employee.Show();
            UC_CustomerManagement1.Hide();
            UC_Sta.Hide();
            UC_ProductManagement1.Hide();
            UC_home.Hide();
            RefreshAllTables();
        }

        private void btn_Logout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.Show();
        }

        private void OpenNewProductForm(object sender, EventArgs e)
        {
            NewProduct newProduct = new NewProduct(this);
            newProduct.Show();
            this.Hide();
        }
    }
}
