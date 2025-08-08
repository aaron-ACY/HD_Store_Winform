using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BCrypt.Net;

namespace shoplo
{
    public partial class NewEmployee : Form
    {
        private Form previousForm;

        public NewEmployee()
        {
            InitializeComponent();
        }

        public NewEmployee(Form caller)
        {
            InitializeComponent();
            previousForm = caller;
        }

        SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");

        private void btn_add_account_Click(object sender, EventArgs e)
        {
            string name = txt_employee_name.Text.Trim();
            string position = txt_position.Text.Trim();
            string role = cbb_role.SelectedItem?.ToString();
            string username = txt_username.Text.Trim();
            string password = txt_password.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(position) ||
                string.IsNullOrEmpty(role) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!checkPass(password))
            {
                MessageBox.Show("Password must be at least 6 characters long and contain uppercase, lowercase, digit, and special character.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqlConnection(connection.ConnectionString))
            {
                conn.Open();

                string checkUserSql = "SELECT COUNT(*) FROM UserAccounts WHERE Username = @username";
                using (var checkCmd = new SqlCommand(checkUserSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", username);
                    int userCount = (int)checkCmd.ExecuteScalar();
                    if (userCount > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string getMaxIdSql = "SELECT ISNULL(MAX(CAST(EmployeeID AS INT)), 0) + 1 FROM Employees";
                int employeeId = 0;
                using (var getIdCmd = new SqlCommand(getMaxIdSql, conn))
                {
                    employeeId = (int)getIdCmd.ExecuteScalar();
                }

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                var trans = conn.BeginTransaction();

                try
                {
                    string empSql = "INSERT INTO Employees (EmployeeID, EmployeeName, Position, Role) VALUES (@id, @name, @position, @role)";
                    using (var cmd = new SqlCommand(empSql, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@id", employeeId);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@position", position);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.ExecuteNonQuery();
                    }

                    string accSql = "INSERT INTO UserAccounts (EmployeeID, Username, PasswordHash, IsFirstLogin) VALUES (@id, @username, @passwordhash, 1)";
                    using (var cmd = new SqlCommand(accSql, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@id", employeeId);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@passwordhash", hashedPassword);
                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Error adding employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool checkPass(string password)
        {
            if (password.Length <= 6) return false;

            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
            }

            this.Close();
        }
    }
}
