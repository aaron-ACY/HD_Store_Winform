using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Fonts;

namespace shoplo
{
    public partial class UC_CustomerManagement : UserControl
    {
        public UC_CustomerManagement()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");

        public void RefreshData()
        {
            load_DGV();
        }


        private void load_DGV()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM vw_CustomerOrdersDetails", connection);
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            customer_data.RowHeadersVisible = false;
            customer_data.DataSource = dt;
            customer_data.ReadOnly = true;
        }
        private void UC_customer_management_Load(object sender, EventArgs e)
        {
            load_DGV();
            txt_customer_name.Enabled = false;
            txt_customer_phone.Enabled = false;
            txt_customer_address.Enabled = false;
            btn_save_changes.Hide();
            btn_edit_customer.Hide();
            btn_remove_customer.Hide();
            btn_cancel.Hide();
        }

        private bool IsValidPhoneNumber(string phone)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(phone, @"^0\d{9}$");
        }

        private bool IsValidName(string name)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-ZÀ-ỹ\s]+$");
        }

        private bool IsValidAddress(string address)
        {
            // Không được chỉ chứa số
            return System.Text.RegularExpressions.Regex.IsMatch(address, @"^(?!\d+$).+");
        }


        private void customer_data_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (customer_data.CurrentRow != null)
            {
                txt_customer_name.Text = customer_data.CurrentRow.Cells[0].Value.ToString();
                txt_customer_phone.Text = customer_data.CurrentRow.Cells[1].Value.ToString();
                txt_customer_address.Text = customer_data.CurrentRow.Cells[2].Value.ToString();
                btn_remove_customer.Show();
                btn_edit_customer.Show();
                btn_save_changes.Show();
            }
        }
        private void btn_add_new_order_Click(object sender, EventArgs e)
        {
            Form parentForm = this.FindForm(); // Lấy form chứa UserControl
            NewOrder orderForm = new NewOrder(parentForm);
            orderForm.Show();
            orderForm.FormClosed += (s, args) => RefreshData();
            parentForm.Hide(); // Ẩn form cha
        }

        private void btn_remove_customer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_customer_name.Text))
            {
                MessageBox.Show("Please select a customer to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                $"Are you sure you want to delete all records for customer '{txt_customer_name.Text}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    // First, delete order history for the customer
                    // First, delete order details for the customer's orders
                    using (SqlCommand deleteOrderDetailsCmd = new SqlCommand(
                        @"DELETE FROM SalesOrderDetails WHERE OrderID IN 
                          (SELECT OrderID FROM SalesOrders WHERE CustomerCode IN 
                            (SELECT CustomerCode FROM Customers WHERE CustomerName = @CustomerName))", connection))
                    {
                        deleteOrderDetailsCmd.Parameters.AddWithValue("@CustomerName", txt_customer_name.Text);
                        if (connection.State != ConnectionState.Open)
                            connection.Open();
                        deleteOrderDetailsCmd.ExecuteNonQuery();
                        connection.Close();
                    }

                    // First, delete order history for the customer
                    using (SqlCommand deleteOrdersCmd = new SqlCommand(
                        @"DELETE FROM SalesOrders WHERE CustomerCode IN 
                          (SELECT CustomerCode FROM Customers WHERE CustomerName = @CustomerName)", connection))
                    {
                        deleteOrdersCmd.Parameters.AddWithValue("@CustomerName", txt_customer_name.Text);
                        if (connection.State != ConnectionState.Open)
                            connection.Open();
                        deleteOrdersCmd.ExecuteNonQuery();
                        connection.Close();
                    }


                    // Then, delete the customer(s) with the same name
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerName = @CustomerName", connection))
                    {
                        cmd.Parameters.AddWithValue("@CustomerName", txt_customer_name.Text);

                        if (connection.State != ConnectionState.Open)
                            connection.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show($"{rowsAffected} customer record(s) deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (connection.State == ConnectionState.Open)
                        connection.Close();
                }
            }
        }

        private void btn_save_changes_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txt_customer_name.Text) || string.IsNullOrWhiteSpace(txt_customer_phone.Text) || string.IsNullOrWhiteSpace(txt_customer_address.Text))
            //{
            //    MessageBox.Show("Please fill in all fields before saving changes.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            string name = txt_customer_name.Text.Trim();
            string phone = txt_customer_phone.Text.Trim();
            string address = txt_customer_address.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Please fill in all fields before saving changes.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidPhoneNumber(phone))
            {
                MessageBox.Show("Phone number must be 10 digits and start with 0.", "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidName(name))
            {
                MessageBox.Show("Name must not contain special characters.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidAddress(address))
            {
                MessageBox.Show("Address must not contain only numbers.", "Invalid Address", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE Customers SET CustomerName = @NewCustomerName, PhoneNumber = @PhoneNumber, Address = @Address WHERE CustomerName = @OldCustomerName", connection))
                {
                    cmd.Parameters.AddWithValue("@NewCustomerName", txt_customer_name.Text);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txt_customer_phone.Text);
                    cmd.Parameters.AddWithValue("@Address", txt_customer_address.Text);
                    cmd.Parameters.AddWithValue("@OldCustomerName", customer_data.CurrentRow.Cells[0].Value.ToString());
                    if (connection.State != ConnectionState.Open)
                        connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show($"{rowsAffected} record(s) updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshData();
                    btn_edit_customer.Show();
                    btn_save_changes.SendToBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
            btn_save_changes.SendToBack();
            btn_cancel.Hide();
            txt_customer_name.Enabled = false;
            txt_customer_phone.Enabled = false;
            txt_customer_address.Enabled = false;
        }

        private void btn_edit_customer_Click(object sender, EventArgs e)
        {
            btn_cancel.Show();
            btn_edit_customer.SendToBack();
            btn_save_changes.BringToFront();
            txt_customer_name.Enabled = true;
            txt_customer_phone.Enabled = true;
            txt_customer_address.Enabled = true;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            btn_cancel.Hide();
            btn_save_changes.SendToBack();
            txt_customer_name.Enabled = false;
            txt_customer_phone.Enabled = false;
            txt_customer_address.Enabled = false;
        }

        private void cbb_filter_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            var filterService = new Filter_function(connection.ConnectionString);

            string name = null;
            string phone = null;
            string address = null;
            string productName = null;
            string sortColumn = null;
            bool sortAscending = true;
            DateTime? minDate = null, maxDate = null;

            switch (cbb_filter_customer.SelectedItem.ToString())
            {
                case "All":
                    break;
                case "Customer Name (A-Z)":
                    sortColumn = "CustomerName";
                    sortAscending = true;
                    break;
                case "Customer Name (Z-A)":
                    sortColumn = "CustomerName";
                    sortAscending = false;
                    break;
                case "Phone (0-9)":
                    sortColumn = "PhoneNumber";
                    sortAscending = true;
                    break;
                case "Phone (9-0)":
                    sortColumn = "PhoneNumber";
                    sortAscending = false;
                    break;
                case "Address (A-Z)":
                    sortColumn = "Address";
                    sortAscending = true;
                    break;
                case "Address (Z-A)":
                    sortColumn = "Address";
                    sortAscending = false;
                    break;
                case "Product Name (A-Z)":
                    sortColumn = "ProductName";
                    sortAscending = true;
                    break;
                case "Product Name (Z-A)":
                    sortColumn = "ProductName";
                    sortAscending = false;
                    break;
                case "Newest-Oldest":
                    sortColumn = "OrderDate";
                    sortAscending = false;
                    break;
                case "Oldest-Newest":
                    sortColumn = "OrderDate";
                    sortAscending = true;
                    break;
            }

            DataTable result = filterService.FilterCustomers(
                name: name,
                phone: phone,
                address: address,
                productName: productName,
                minDate: minDate,
                maxDate: maxDate
            );

            if (!string.IsNullOrEmpty(sortColumn) && result != null)
            {
                string sortOrder = sortAscending ? "ASC" : "DESC";
                result.DefaultView.Sort = $"{sortColumn} {sortOrder}";
                customer_data.DataSource = result.DefaultView.ToTable();
            }
            else
            {
                customer_data.DataSource = result;
            }
        }



        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_search.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                RefreshData(); // Reset lại bảng nếu rỗng
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"
                SELECT * FROM vw_CustomerOrdersDetails
                WHERE CustomerName LIKE @keyword 
                      OR PhoneNumber LIKE @keyword 
                      OR Address LIKE @keyword 
                      OR ProductName LIKE @keyword";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    customer_data.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm khách hàng: " + ex.Message);
            }
        }

        private void txt_search_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txt_search.Text))
            {
                txt_search.Text = "";
                RefreshData(); // Reset bảng khi rời khỏi ô tìm kiếm
            }
        }




        private void btn_print_bill_Click(object sender, EventArgs e)
        {
            if (customer_data.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer/order to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get data from selected row
            string customerName = customer_data.CurrentRow.Cells[0].Value?.ToString() ?? "";
            string phone = customer_data.CurrentRow.Cells[1].Value?.ToString() ?? "";
            string address = customer_data.CurrentRow.Cells[2].Value?.ToString() ?? "";
            string productName = customer_data.CurrentRow.Cells[6].Value?.ToString() ?? "";
            string quantity = customer_data.CurrentRow.Cells[8].Value?.ToString() ?? "";
            string price = customer_data.CurrentRow.Cells[7].Value?.ToString() ?? "";
            string orderDate = customer_data.CurrentRow.Cells[4].Value?.ToString() ?? "";
            string total = customer_data.CurrentRow.Cells[9].Value?.ToString() ?? "";

            // Ask user where to save PDF
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF files (*.pdf)|*.pdf";
                sfd.FileName = $"Invoice_{customerName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Use PdfSharp to create PDF (add PdfSharp reference via NuGet)
                    PdfSharp.Pdf.PdfDocument doc = new PdfSharp.Pdf.PdfDocument();
                    doc.Info.Title = "Invoice";
                    PdfSharp.Pdf.PdfPage page = doc.AddPage();
                    PdfSharp.Drawing.XGraphics gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page);
                    PdfSharp.Drawing.XFont font = new PdfSharp.Drawing.XFont("Arial", 12, PdfSharp.Drawing.XFontStyleEx.Regular);
                    int y = 40;
                    gfx.DrawString("INVOICE", new PdfSharp.Drawing.XFont("Arial", 18, PdfSharp.Drawing.XFontStyleEx.Regular), PdfSharp.Drawing.XBrushes.Black, 220, y);
                    y += 40;
                    gfx.DrawString($"Customer Name: {customerName}", font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    y += 25;
                    gfx.DrawString($"Phone: {phone}", font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    y += 25;
                    gfx.DrawString($"Address: {address}", font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    y += 25;
                    gfx.DrawString($"Order Date: {orderDate}", font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    y += 40;
                    gfx.DrawString("Product", font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    gfx.DrawString("Quantity", font, PdfSharp.Drawing.XBrushes.Black, 200, y);
                    gfx.DrawString("Price", font, PdfSharp.Drawing.XBrushes.Black, 300, y);
                    y += 20;
                    gfx.DrawLine(PdfSharp.Drawing.XPens.Black, 40, y, 400, y);
                    y += 20;
                    gfx.DrawString(productName, font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    gfx.DrawString(quantity, font, PdfSharp.Drawing.XBrushes.Black, 200, y);
                    gfx.DrawString(price, font, PdfSharp.Drawing.XBrushes.Black, 300, y);
                    y += 40;
                    gfx.DrawString($"Total: {total}", new PdfSharp.Drawing.XFont("Arial", 12, PdfSharp.Drawing.XFontStyleEx.Regular), PdfSharp.Drawing.XBrushes.Black, 300, y);

                    doc.Save(sfd.FileName);
                    doc.Close();
                    MessageBox.Show("Invoice PDF generated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
