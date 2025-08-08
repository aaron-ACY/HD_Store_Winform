//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace shoplo
//{
//    public partial class NewOrder : Form
//    {
//        private Form previousForm;
//        public NewOrder(Form callerForm)
//        {
//            InitializeComponent();
//            txt_qty_sold.TextChanged += txt_qty_sold_TextChanged;
//            txt_sell_price.TextChanged += txt_sell_price_TextChanged;
//            previousForm = callerForm;
//        }
//        private void newOrder_Load(object sender, EventArgs e)
//        {
//            LoadProductsToComboBox();
//            txt_inven_sq.Enabled = false;
//            txt_sell_price.Enabled = false;
//        }
//        private SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");
//        private void LoadProductsToComboBox()
//        {
//            cmb_products.DataSource = null;
//            cmb_products.DisplayMember = "ProductName";
//            cmb_products.ValueMember = "ProductCode";

//            DataTable dt = new DataTable();
//            string connStr = "Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True";
//            using (SqlConnection conn = new SqlConnection(connStr))
//            using (SqlCommand cmd = new SqlCommand("SELECT ProductCode, ProductName FROM Products", conn))
//            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
//            {
//                conn.Open();
//                adapter.Fill(dt);
//            }

//            cmb_products.DataSource = dt;
//        }
//        // Pseudocode:
//        // 1. On Add button click, get txt_emp_name.Text.
//        // 2. Check if employee exists in Employees table (by name).
//        // 3. If not found, show error and return.
//        // 4. If found, allow order creation as before.
//        // 5. When inserting order, also insert employee name into CustomerOrdersDetails view (if possible).
//        //    - If CustomerOrdersDetails is a view, insert into underlying table with employee name.
//        //    - Otherwise, update logic to include employee name in the join/insert.

//        private void btn_add_customer_Click(object sender, EventArgs e)
//        {
//            string empName = txt_emp_name.Text.Trim();
//            if (string.IsNullOrWhiteSpace(empName))
//            {
//                MessageBox.Show("Please enter an employee name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // Check if employee exists
//            bool employeeExists = false;
//            string employeeID = "";
//            using (SqlConnection empConn = new SqlConnection(connection.ConnectionString))
//            using (SqlCommand empCmd = new SqlCommand("SELECT EmployeeID FROM Employees WHERE EmployeeName = @EmployeeName", empConn))
//            {
//                empCmd.Parameters.AddWithValue("@EmployeeName", empName);
//                empConn.Open();
//                var result = empCmd.ExecuteScalar();
//                if (result != null)
//                {
//                    employeeExists = true;
//                    employeeID = result.ToString();
//                }
//            }

//            if (!employeeExists)
//            {
//                MessageBox.Show("Employee name not found in database.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // --- Existing validation and order logic below ---

//            Random rnd = new Random();
//            string customerCode = rnd.Next(1000000000, int.MaxValue).ToString();
//            string orderID = rnd.Next(1000000000, int.MaxValue).ToString();
//            string orderdetailID = rnd.Next(1000000000, int.MaxValue).ToString();

//            if (cmb_products.SelectedValue == null)
//            {
//                MessageBox.Show("Please select a product.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            int inventoryQty = 0;
//            int.TryParse(txt_inven_sq.Text, out inventoryQty);
//            if (inventoryQty == 0)
//            {
//                MessageBox.Show("Selected product is out of stock.", "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            int quantitySold;
//            if (!int.TryParse(txt_qty_sold.Text, out quantitySold) || quantitySold <= 0)
//            {
//                MessageBox.Show("Please enter a valid quantity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            if (quantitySold > inventoryQty)
//            {
//                MessageBox.Show("Sold quantity cannot exceed available inventory.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            string customerName = txt_customer_name.Text.Trim();
//            string phone = txt_customer_phone.Text.Trim();
//            string address = txt_customer_address.Text.Trim();
//            string productCode = cmb_products.SelectedValue.ToString();
//            DateTime orderDate = txt_order_date.Value;

//            if (string.IsNullOrWhiteSpace(customerName) ||
//                string.IsNullOrWhiteSpace(phone) ||
//                string.IsNullOrWhiteSpace(address))
//            {
//                MessageBox.Show("Please fill in all customer details.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            bool customerExists = false;
//            using (SqlConnection checkConn = new SqlConnection(connection.ConnectionString))
//            using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Customers WHERE CustomerName = @CustomerName", checkConn))
//            {
//                checkCmd.Parameters.AddWithValue("@CustomerName", customerName);
//                checkConn.Open();
//                int count = (int)checkCmd.ExecuteScalar();
//                customerExists = count > 0;
//            }

//            try
//            {
//                connection.Open();
//                using (SqlTransaction transaction = connection.BeginTransaction())
//                {
//                    if (customerExists)
//                    {
//                        using (SqlCommand updateCmd = new SqlCommand(@"
//                            UPDATE Customers
//                            SET CustomerName = @CustomerName, PhoneNumber = @PhoneNumber, Address = @Address
//                            WHERE CustomerName = @CustomerName", connection, transaction))
//                        {
//                            updateCmd.Parameters.AddWithValue("@CustomerName", customerName);
//                            updateCmd.Parameters.AddWithValue("@PhoneNumber", phone);
//                            updateCmd.Parameters.AddWithValue("@Address", address);
//                            updateCmd.ExecuteNonQuery();
//                        }
//                    }

//                    decimal totalBill = 0;
//                    decimal.TryParse(lb_total_bill.Text, out totalBill);

//                    using (SqlCommand cmdSalesOrders = new SqlCommand(@"
//                        INSERT INTO SalesOrders (OrderID, OrderDate, CustomerCode, EmployeeID)
//                        VALUES (@OrderID, @OrderDate, @CustomerCode, @EmployeeID)", connection, transaction))
//                    {
//                        cmdSalesOrders.Parameters.AddWithValue("@OrderID", orderID);
//                        cmdSalesOrders.Parameters.AddWithValue("@CustomerCode", customerCode);
//                        cmdSalesOrders.Parameters.AddWithValue("@OrderDate", orderDate);
//                        cmdSalesOrders.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmdSalesOrders.ExecuteNonQuery();
//                    }

//                    using (SqlCommand cmdSalesOrderDetails = new SqlCommand(@"
//                        INSERT INTO SalesOrderDetails (OrderID, OrderDetailID, ProductCode, QuantitySold, UnitPrice)
//                        VALUES (@OrderID, @OrderDetailID, @ProductCode, @QuantitySold, @UnitPrice)", connection, transaction))
//                    {
//                        cmdSalesOrderDetails.Parameters.AddWithValue("@OrderID", orderID);
//                        cmdSalesOrderDetails.Parameters.AddWithValue("@OrderDetailID", orderdetailID);
//                        cmdSalesOrderDetails.Parameters.AddWithValue("@ProductCode", productCode);
//                        cmdSalesOrderDetails.Parameters.AddWithValue("@QuantitySold", quantitySold);
//                        cmdSalesOrderDetails.Parameters.AddWithValue("@UnitPrice", decimal.Parse(lb_total_bill.Text));
//                        cmdSalesOrderDetails.ExecuteNonQuery();
//                    }

//                    using (SqlCommand cmdCustomers = new SqlCommand(@"
//                        INSERT INTO Customers (CustomerCode, CustomerName, PhoneNumber, Address)
//                        VALUES (@CustomerCode, @CustomerName, @PhoneNumber, @Address)", connection, transaction))
//                    {
//                        cmdCustomers.Parameters.AddWithValue("@CustomerCode", customerCode);
//                        cmdCustomers.Parameters.AddWithValue("@CustomerName", customerName);
//                        cmdCustomers.Parameters.AddWithValue("@PhoneNumber", phone);
//                        cmdCustomers.Parameters.AddWithValue("@Address", address);
//                        cmdCustomers.ExecuteNonQuery();
//                    }

//                    using (SqlCommand updateQty = new SqlCommand(@"
//                        UPDATE Products 
//                        SET InventoryQuantity = InventoryQuantity - @QuantitySold 
//                        WHERE ProductCode = @ProductCode", connection, transaction))
//                    {
//                        updateQty.Parameters.AddWithValue("@QuantitySold", quantitySold);
//                        updateQty.Parameters.AddWithValue("@ProductCode", productCode);
//                        updateQty.ExecuteNonQuery();
//                    }

//                    transaction.Commit();
//                    ResetForm();
//                }
//                MessageBox.Show("Customer and order saved, product sold and inventory updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                LoadProductsToComboBox();

//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                if (connection.State == ConnectionState.Open)
//                    connection.Close();
//            }
//        }

//        private void cmb_products_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (cmb_products.SelectedValue == null)
//            {
//                txt_inven_sq.Text = "";
//                txt_sell_price.Text = "";
//                lb_total_bill.Text = "";
//                return;
//            }
//            string productCode = cmb_products.SelectedValue.ToString();
//            string connStr = "Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True";
//            int inventoryQty = 0;
//            decimal sellPrice = 0;

//            using (SqlConnection conn = new SqlConnection(connStr))
//            using (SqlCommand cmd = new SqlCommand("SELECT InventoryQuantity, SellingPrice FROM Products WHERE ProductCode = @ProductCode", conn))
//            {
//                cmd.Parameters.AddWithValue("@ProductCode", productCode);
//                conn.Open();
//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    if (reader.Read())
//                    {
//                        inventoryQty = reader["InventoryQuantity"] != DBNull.Value ? Convert.ToInt32(reader["InventoryQuantity"]) : 0;
//                        sellPrice = reader["SellingPrice"] != DBNull.Value ? Convert.ToDecimal(reader["SellingPrice"]) : 0;
//                    }
//                }
//            }
//            txt_inven_sq.Text = inventoryQty.ToString();
//            txt_sell_price.Text = sellPrice.ToString("0.##");
//            UpdateTotalBill();
//        }

//        private void txt_qty_sold_TextChanged(object sender, EventArgs e)
//        {
//            int quantity = 0;
//            if (int.TryParse(txt_qty_sold.Text, out quantity))
//            {
//                if (quantity > 999)
//                {
//                    txt_qty_sold.Text = "999";
//                    txt_qty_sold.SelectionStart = txt_qty_sold.Text.Length;
//                    return;
//                }
//            }
//            UpdateTotalBill();
//        }

//        private void txt_sell_price_TextChanged(object sender, EventArgs e)
//        {
//            UpdateTotalBill();
//        }

//        private void UpdateTotalBill()
//        {
//            decimal sellPrice = 0;
//            int quantity = 0;
//            decimal total = 0;

//            decimal.TryParse(txt_sell_price.Text, out sellPrice);
//            int.TryParse(txt_qty_sold.Text, out quantity);

//            total = sellPrice * quantity;
//            lb_total_bill.Text = total.ToString("0.##");
//        }

//        private void btn_Back_Click(object sender, EventArgs e)
//        {
//            this.Hide(); // Ẩn form hiện tại
//            previousForm.Show(); // Hiện form trước đó
//            this.Close(); // (Tùy chọn) đóng form nếu không cần nữa
//        }

//        //Reset all
//        private void ResetForm()
//        {
//            txt_customer_name.Clear();
//            txt_customer_phone.Clear();
//            txt_customer_address.Clear();
//            txt_emp_name.Clear();

//            cmb_products.SelectedIndex = -1;

//            txt_inven_sq.Clear();
//            txt_sell_price.Clear();
//            txt_qty_sold.Clear();
//            lb_total_bill.Text = "";

//            txt_order_date.Value = DateTime.Now;
//        }
//    }
//}


// code mới
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace shoplo
{
    public partial class NewOrder : Form
    {
        private Form previousForm;
        private SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");

        public NewOrder(Form callerForm)
        {
            InitializeComponent();
            txt_qty_sold.TextChanged += txt_qty_sold_TextChanged;
            txt_sell_price.TextChanged += txt_sell_price_TextChanged;
            previousForm = callerForm;
        }

        private void newOrder_Load(object sender, EventArgs e)
        {
            LoadProductsToComboBox();
            LoadSalesEmployeesToComboBox();
            txt_inven_sq.Enabled = false;
            txt_sell_price.Enabled = false;
        }

        private void LoadProductsToComboBox()
        {
            cmb_products.DataSource = null;
            cmb_products.DisplayMember = "ProductName";
            cmb_products.ValueMember = "ProductCode";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connection.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT ProductCode, ProductName FROM Products", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(dt);
            }

            cmb_products.DataSource = dt;
        }

        private void LoadSalesEmployeesToComboBox()
        {
            cmb_employees.DataSource = null;
            cmb_employees.DisplayMember = "EmployeeName";
            cmb_employees.ValueMember = "EmployeeID";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connection.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT EmployeeID, EmployeeName, Role FROM Employees", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(dt);
            }

            DataTable filteredDt = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                if (row["Role"] != DBNull.Value)
                {
                    string role = row["Role"].ToString().Trim();
                    if (string.Equals(role, "sales staff", StringComparison.OrdinalIgnoreCase))
                    {
                        filteredDt.ImportRow(row);
                    }
                }
            }

            cmb_employees.DataSource = filteredDt;
        }

        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^0\d{9}$");
        }

        private bool IsValidAddress(string address)
        {
            return Regex.IsMatch(address, @"^[\p{L}0-9\s\.,\-]+$") && !Regex.IsMatch(address, @"^\d+$");
        }

        private void btn_add_customer_Click(object sender, EventArgs e)
        {
            if (cmb_employees.SelectedValue == null)
            {
                MessageBox.Show("Please select an employee.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string employeeID = cmb_employees.SelectedValue.ToString();

            Random rnd = new Random();
            string customerCode = rnd.Next(1000000000, int.MaxValue).ToString();
            string orderID = rnd.Next(1000000000, int.MaxValue).ToString();
            string orderdetailID = rnd.Next(1000000000, int.MaxValue).ToString();

            if (cmb_products.SelectedValue == null)
            {
                MessageBox.Show("Please select a product.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int inventoryQty = 0;
            int.TryParse(txt_inven_sq.Text, out inventoryQty);
            if (inventoryQty == 0)
            {
                MessageBox.Show("Selected product is out of stock.", "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantitySold;
            if (!int.TryParse(txt_qty_sold.Text, out quantitySold) || quantitySold <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (quantitySold > inventoryQty)
            {
                MessageBox.Show("Sold quantity cannot exceed available inventory.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string customerName = txt_customer_name.Text.Trim();
            string phone = txt_customer_phone.Text.Trim();
            string address = txt_customer_address.Text.Trim();
            string productCode = cmb_products.SelectedValue.ToString();
            DateTime orderDate = txt_order_date.Value;

            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Please enter the customer name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Phone number must be 10 digits, start with 0, and contain no other characters.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidAddress(address))
            {
                MessageBox.Show("Address must not contain special characters or be only digits.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool customerExists = false;
            using (SqlConnection checkConn = new SqlConnection(connection.ConnectionString))
            using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Customers WHERE CustomerName = @CustomerName", checkConn))
            {
                checkCmd.Parameters.AddWithValue("@CustomerName", customerName);
                checkConn.Open();
                int count = (int)checkCmd.ExecuteScalar();
                customerExists = count > 0;
            }

            try
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    if (customerExists)
                    {
                        using (SqlCommand updateCmd = new SqlCommand(@"
                            UPDATE Customers
                            SET PhoneNumber = @PhoneNumber, Address = @Address
                            WHERE CustomerName = @CustomerName", connection, transaction))
                        {
                            updateCmd.Parameters.AddWithValue("@CustomerName", customerName);
                            updateCmd.Parameters.AddWithValue("@PhoneNumber", phone);
                            updateCmd.Parameters.AddWithValue("@Address", address);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand cmdCustomers = new SqlCommand(@"
                            INSERT INTO Customers (CustomerCode, CustomerName, PhoneNumber, Address)
                            VALUES (@CustomerCode, @CustomerName, @PhoneNumber, @Address)", connection, transaction))
                        {
                            cmdCustomers.Parameters.AddWithValue("@CustomerCode", customerCode);
                            cmdCustomers.Parameters.AddWithValue("@CustomerName", customerName);
                            cmdCustomers.Parameters.AddWithValue("@PhoneNumber", phone);
                            cmdCustomers.Parameters.AddWithValue("@Address", address);
                            cmdCustomers.ExecuteNonQuery();
                        }
                    }

                    decimal totalBill = 0;
                    decimal.TryParse(lb_total_bill.Text, out totalBill);

                    using (SqlCommand cmdSalesOrders = new SqlCommand(@"
                        INSERT INTO SalesOrders (OrderID, OrderDate, CustomerCode, EmployeeID)
                        VALUES (@OrderID, @OrderDate, @CustomerCode, @EmployeeID)", connection, transaction))
                    {
                        cmdSalesOrders.Parameters.AddWithValue("@OrderID", orderID);
                        cmdSalesOrders.Parameters.AddWithValue("@CustomerCode", customerCode);
                        cmdSalesOrders.Parameters.AddWithValue("@OrderDate", orderDate);
                        cmdSalesOrders.Parameters.AddWithValue("@EmployeeID", employeeID);
                        cmdSalesOrders.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdSalesOrderDetails = new SqlCommand(@"
                        INSERT INTO SalesOrderDetails (OrderID, OrderDetailID, ProductCode, QuantitySold, UnitPrice)
                        VALUES (@OrderID, @OrderDetailID, @ProductCode, @QuantitySold, @UnitPrice)", connection, transaction))
                    {
                        cmdSalesOrderDetails.Parameters.AddWithValue("@OrderID", orderID);
                        cmdSalesOrderDetails.Parameters.AddWithValue("@OrderDetailID", orderdetailID);
                        cmdSalesOrderDetails.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdSalesOrderDetails.Parameters.AddWithValue("@QuantitySold", quantitySold);
                        cmdSalesOrderDetails.Parameters.AddWithValue("@UnitPrice", totalBill);
                        cmdSalesOrderDetails.ExecuteNonQuery();
                    }

                    using (SqlCommand updateQty = new SqlCommand(@"
                        UPDATE Products 
                        SET InventoryQuantity = InventoryQuantity - @QuantitySold 
                        WHERE ProductCode = @ProductCode", connection, transaction))
                    {
                        updateQty.Parameters.AddWithValue("@QuantitySold", quantitySold);
                        updateQty.Parameters.AddWithValue("@ProductCode", productCode);
                        updateQty.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    ResetForm();
                    MessageBox.Show("Customer and order saved, product sold and inventory updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductsToComboBox();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private void cmb_products_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_products.SelectedValue == null)
            {
                txt_inven_sq.Text = "";
                txt_sell_price.Text = "";
                lb_total_bill.Text = "";
                return;
            }
            string productCode = cmb_products.SelectedValue.ToString();
            int inventoryQty = 0;
            decimal sellPrice = 0;

            using (SqlConnection conn = new SqlConnection(connection.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT InventoryQuantity, SellingPrice FROM Products WHERE ProductCode = @ProductCode", conn))
            {
                cmd.Parameters.AddWithValue("@ProductCode", productCode);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        inventoryQty = reader["InventoryQuantity"] != DBNull.Value ? Convert.ToInt32(reader["InventoryQuantity"]) : 0;
                        sellPrice = reader["SellingPrice"] != DBNull.Value ? Convert.ToDecimal(reader["SellingPrice"]) : 0;
                    }
                }
            }

            txt_inven_sq.Text = inventoryQty.ToString();
            txt_sell_price.Text = sellPrice.ToString("0.##");
            UpdateTotalBill();
        }

        private void txt_qty_sold_TextChanged(object sender, EventArgs e)
        {
            int quantity = 0;
            if (int.TryParse(txt_qty_sold.Text, out quantity))
            {
                if (quantity > 999)
                {
                    txt_qty_sold.Text = "999";
                    txt_qty_sold.SelectionStart = txt_qty_sold.Text.Length;
                    return;
                }
            }
            UpdateTotalBill();
        }

        private void txt_sell_price_TextChanged(object sender, EventArgs e)
        {
            UpdateTotalBill();
        }

        private void UpdateTotalBill()
        {
            decimal sellPrice = 0;
            int quantity = 0;
            decimal total = 0;

            decimal.TryParse(txt_sell_price.Text, out sellPrice);
            int.TryParse(txt_qty_sold.Text, out quantity);

            total = sellPrice * quantity;
            lb_total_bill.Text = total.ToString("0.##");
        }

        private void ResetForm()
        {
            txt_customer_name.Clear();
            txt_customer_phone.Clear();
            txt_customer_address.Clear();
            txt_qty_sold.Clear();
            txt_inven_sq.Clear();
            txt_sell_price.Clear();
            lb_total_bill.Text = "";
            cmb_products.SelectedIndex = -1;
            cmb_employees.SelectedIndex = -1;
            txt_order_date.Value = DateTime.Now;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
            this.Close();
        }
    }
}
