using System;
using System.Windows.Forms;

namespace shoplo
{
    public partial class Warehouse : Form
    {
        public Warehouse(string role)
        {
            InitializeComponent();

            UC_Home1.SetGreeting(role);
            uC_ProductManagement1.Hide();
            UC_Home1.Show();

            // Gắn sự kiện mở form NewProduct từ UC_ProductManagement
            uC_ProductManagement1.AddProductClicked += OpenNewProductForm;
        }

        private void Warehouse_Load(object sender, EventArgs e)
        {
            RefreshAllTables();
        }

        private void RefreshAllTables()
        {
            uC_ProductManagement1.RefreshData();
        }

        private void btn_product_management_Click(object sender, EventArgs e)
        {
            uC_ProductManagement1.Show();
            UC_Home1.Hide();
            RefreshAllTables();
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            UC_Home1.Show();
            uC_ProductManagement1.Hide();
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


//UC_Sta