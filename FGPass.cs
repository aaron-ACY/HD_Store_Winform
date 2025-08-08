using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shoplo
{
    public partial class FGPass : Form
    {
        // This form is used to change the password for an employee
        //empName = Employee Name
        //empID = Employee ID
        //empPosition = Employee Position
        //username = Username
        //newPassword = New Password
        //confirmPassword = Confirm Password

        public string connectionString = "Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True";
        public FGPass()
        {
            InitializeComponent();
        }

        private void fgpassForm_Load(object sender, EventArgs e)
        {
            txt_em_name.Focus();
            this.AcceptButton = btn_changepass;
        }

        private void btn_changepass_Click(object sender, EventArgs e) // Event handler for the Change Password button
        {
            string empName = txt_em_name.Text.Trim();
            string empID = txt_em_id.Text.Trim();
            string empPosition = txt_em_position.Text.Trim();
            string username = txt_username.Text.Trim();
            string newPassword = txt_password.Text;
            string confirmPassword = txt_confirm_pass.Text;

            if (!validate_inputs(empName, empID, empPosition, username, newPassword, confirmPassword))
                return;
            if (!employee_authenticate(empName, empID, empPosition, username))
            {
                MessageBox.Show("Employee information does not match our records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            if (update_password(username, hashedPassword))
            {
                MessageBox.Show("Password changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool validate_inputs(string empName, string empID, string empPosition, string username, string newPassword, string confirmPassword) // Method to validate the input fields
        {
            if (string.IsNullOrWhiteSpace(empName) ||
                string.IsNullOrWhiteSpace(empID) ||
                string.IsNullOrWhiteSpace(empPosition) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!check_pass(newPassword))
            {
                MessageBox.Show("Password must be at least 6 characters long and contain uppercase, lowercase, digit, and special character.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool employee_authenticate(string empName, string empId, string empPosition, string username) // Method to authenticate the employee based on the provided information
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM Employees e
                                     INNER JOIN UserAccounts u ON e.EmployeeID = u.EmployeeID
                                     WHERE e.EmployeeName = @empName AND e.EmployeeID = @empId
                                     AND e.Position = @empPosition AND u.Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@empName", empName);
                    cmd.Parameters.AddWithValue("@empId", empId);
                    cmd.Parameters.AddWithValue("@empPosition", empPosition);
                    cmd.Parameters.AddWithValue("@username", username);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private bool update_password(string username, string hashedPassword) // Method to update the password in the database
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE UserAccounts SET PasswordHash = @password WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@username", username);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private bool check_pass(string password) // Method to check if the password meets the security policy requirements
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                return false;
            }
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    hasUpper = true;
                if (char.IsLower(c))
                    hasLower = true;
                if (char.IsDigit(c))
                    hasDigit = true;
                if (!char.IsLetterOrDigit(c))
                    hasSpecial = true;
                if (hasUpper && hasLower && hasDigit && hasSpecial)
                    return true;
            }
            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

    }
}
