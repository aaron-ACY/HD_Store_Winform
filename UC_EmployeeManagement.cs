using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Input;

namespace shoplo
{
    public partial class UserControl3 : UserControl
    {
        public UserControl3()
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
            SqlCommand cmd = new SqlCommand("SELECT * FROM vw_EmployeeInformations", connection);
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            ad.Fill(dt);

            employee_data.DataSource = dt;
            employee_data.RowHeadersVisible = false;
            employee_data.ReadOnly = true;
        }

        private void UC_employee_management_Load(object sender, EventArgs e)
        {
            load_DGV();
            txt_employee_name.Enabled = false;
            txt_position.Enabled = false;
            cbb_role.Enabled = false;
            btn_edit_employee.Hide();
            btn_remove_employee.Hide();
            btn_cancel.Hide();
            btn_save_changes.Hide();
        }

        private void btn_add_employee_Click(object sender, EventArgs e)
        {
            Form parentForm = this.FindForm();
            if (parentForm != null)
            {
                NewEmployee regForm = new NewEmployee(parentForm);
                regForm.FormClosed += (s, args) =>
                {
                    parentForm.Show();
                    RefreshData();
                };
                parentForm.Hide();
                regForm.Show();
            }
        }

        private void employee_data_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (employee_data.CurrentRow != null)
            {
                txt_employee_name.Text = employee_data.CurrentRow.Cells[1].Value.ToString();
                txt_position.Text = employee_data.CurrentRow.Cells[2].Value.ToString();
                cbb_role.Text = employee_data.CurrentRow.Cells[3].Value.ToString();
                btn_edit_employee.Show();
                btn_edit_employee.BringToFront();
                btn_remove_employee.Show();
                btn_save_changes.Hide();
                btn_cancel.Hide();
            }
        }

        private void btn_remove_employee_Click(object sender, EventArgs e)
        {
            if (employee_data.CurrentRow == null)
            {
                MessageBox.Show("Please select an employee to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedEmployeeId = Convert.ToInt32(employee_data.CurrentRow.Cells[0].Value);
            string selectedUsername = employee_data.CurrentRow.Cells[4].Value.ToString();
            string currentUsername = Login.CurrentUsername;
            if (selectedUsername == currentUsername)
            {
                MessageBox.Show("You cannot remove your own account while logged in.", "Operation Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to remove this employee and their account?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            try
            {
                connection.Open();

                using (SqlCommand cmdAccount = new SqlCommand("DELETE FROM UserAccounts WHERE EmployeeID = @EmployeeID", connection))
                {
                    cmdAccount.Parameters.AddWithValue("@EmployeeID", selectedEmployeeId);
                    cmdAccount.ExecuteNonQuery();
                }

                using (SqlCommand cmdEmployee = new SqlCommand("DELETE FROM Employees WHERE EmployeeID = @EmployeeID", connection))
                {
                    cmdEmployee.Parameters.AddWithValue("@EmployeeID", selectedEmployeeId);
                    cmdEmployee.ExecuteNonQuery();
                }

                MessageBox.Show("Employee and account removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_edit_employee_Click(object sender, EventArgs e)
        {
            btn_save_changes.Show();
            btn_cancel.Show();
            btn_edit_employee.Hide();
            txt_employee_name.Enabled = true;
            txt_position.Enabled = true;
            cbb_role.Enabled = true;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            btn_edit_employee.Show();
            btn_cancel.Hide();
            btn_save_changes.Hide();
            txt_employee_name.Enabled = false;
            txt_position.Enabled = false;
            cbb_role.Enabled = false;
        }

        private void btn_save_changes_Click(object sender, EventArgs e)
        {
            if (employee_data.CurrentRow == null)
            {
                MessageBox.Show("Please select an employee to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txt_employee_name.Text.Trim();
            string position = txt_position.Text.Trim();
            string role = cbb_role.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(position) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int employeeId = Convert.ToInt32(employee_data.CurrentRow.Cells[0].Value);
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Employees SET EmployeeName = @name, Position = @position, Role = @role WHERE EmployeeID = @EmployeeID", connection))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@position", position);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Employee details updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                UC_employee_management_Load(sender, e);
                btn_edit_employee.Show();
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbb_filter_employee_SelectedIndexChanged(object sender, EventArgs e)
        {
            var filterService = new Filter_function(connection.ConnectionString);

            string name = null, position = null, role = null, sortColumn = null;
            bool ascending = true;

            switch (cbb_filter_employee.SelectedItem.ToString())
            {
                case "All": break;
                case "Admin": role = "Admin"; break;
                case "Sale": role = "Sale Staff"; break;
                case "Warehouse": role = "Warehouse Staff"; break;
                case "Employee Name (A-Z)": sortColumn = "EmployeeName"; ascending = true; break;
                case "Employee Name (Z-A)": sortColumn = "EmployeeName"; ascending = false; break;
            }

            DataTable result = filterService.FilterEmployees(name, position, role);

            if (!string.IsNullOrEmpty(sortColumn))
            {
                DataView dv = result.DefaultView;
                dv.Sort = $"{sortColumn} {(ascending ? "ASC" : "DESC")}";
                employee_data.DataSource = dv.ToTable();
            }
            else
            {
                employee_data.DataSource = result;
            }
        }

        //private void btn_search_Click(object sender, EventArgs e)
        //{
        //    var searchService = new Search_function(connection.ConnectionString);
        //    string keyword = txt_search.Text.Trim();
        //    employee_data.DataSource = searchService.SearchEmployees(keyword);
        //}

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_search.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                RefreshData();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True"))
                {
                    conn.Open();

                    string query = @"
                SELECT EmployeeID, EmployeeName, Position, Role, Username
                FROM vw_EmployeeInformations
                WHERE 
                    EmployeeName LIKE @keyword OR 
                    EmployeeID LIKE @keyword OR 
                    Position LIKE @keyword OR 
                    Role LIKE @keyword OR 
                    Username LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        employee_data.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void txt_search_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_search.Text.Trim()))
            {
                RefreshData(); // reset nếu ô tìm kiếm rỗng khi mất focus
            }
        }

    }
}


