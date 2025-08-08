using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shoplo
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        string connectionString = "Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True";

        public static string CurrentUsername { get; private set; }

        private void loginForm_Load(object sender, EventArgs e)
        {
            txt_password.PasswordChar = '•';
            this.AcceptButton = btn_loggin;
        }

        private void btn_loggin_Click(object sender, EventArgs e)
        {
            string currentUsername = txt_username.Text.Trim();
            string password = txt_password.Text.Trim();

            if (string.IsNullOrEmpty(currentUsername) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string accQuery = "SELECT PasswordHash, EmployeeID FROM UserAccounts WHERE Username = @username";
                    using (SqlCommand accCmd = new SqlCommand(accQuery, conn))
                    {
                        accCmd.Parameters.AddWithValue("@username", currentUsername);
                        using (SqlDataReader reader = accCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash = reader["PasswordHash"].ToString();
                                int emID = Convert.ToInt32(reader["EmployeeID"]);

                                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                                {
                                    reader.Close();

                                    string roleQuery = "SELECT Role FROM Employees WHERE EmployeeID = @emid";
                                    using (SqlCommand roleCmd = new SqlCommand(roleQuery, conn))
                                    {
                                        roleCmd.Parameters.AddWithValue("@emid", emID);
                                        object roleObj = roleCmd.ExecuteScalar();

                                        if (roleObj != null)
                                        {
                                            string role = roleObj.ToString();
                                            CurrentUsername = currentUsername;

                                            check_if_first_login(currentUsername);

                                            Form nextForm = null;
                                            //if (role == "Admin")
                                            //{
                                            //    nextForm = new ADForm();
                                            //}
                                            //else if (role == "Sales Staff")
                                            //{
                                            //    nextForm = new Sale();
                                            //}
                                            //else if (role == "Warehouse Staff")
                                            //{
                                            //    nextForm = new Warehouse();
                                            //}
                                            if (role == "Admin")
                                            {
                                                nextForm = new ADForm(role);
                                            }
                                            else if (role == "Sales Staff")
                                            {
                                                nextForm = new Sale(role);
                                            }
                                            else if (role == "Warehouse Staff")
                                            {
                                                nextForm = new Warehouse(role);
                                            }
                                            else
                                            {
                                                MessageBox.Show("Unknown role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                return;
                                            }

                                            nextForm.FormClosed += (s, args) =>
                                            {
                                                this.Show();
                                                txt_password.Clear();
                                            };

                                            MessageBox.Show($"Login successful with: {role}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            this.Hide();
                                            nextForm.Show();
                                        }
                                        else
                                        {
                                            MessageBox.Show("Cannot find this user role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Incorrect username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Incorrect username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void check_if_first_login(string currentUsername)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT IsFirstLogin FROM UserAccounts WHERE Username = @username";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", currentUsername);
                        object isFirstLoginObj = cmd.ExecuteScalar();

                        if (isFirstLoginObj != null && Convert.ToBoolean(isFirstLoginObj))
                        {
                            MessageBox.Show($"Account '{currentUsername}' needs to reset password at first login!", "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            FGPass fgForm = new FGPass();
                            fgForm.ShowDialog();

                            string updateQuery = "UPDATE UserAccounts SET IsFirstLogin = 0 WHERE Username = @username";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@username", currentUsername);
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void link_forgotpass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FGPass fgpassForm = new FGPass();
            fgpassForm.Show();
        }

        private async void chk_show_pass_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_showpass.Checked)
            {
                txt_password.PasswordChar = '\0';
                await Task.Delay(2000);
                cb_showpass.Checked = false;
            }
            else
            {
                txt_password.PasswordChar = '•';
            }
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NewEmployee regForm = new NewEmployee(this);
            regForm.FormClosed += (s, args) => this.Show();
            regForm.Show();
            this.Hide();
        }
    }
}
