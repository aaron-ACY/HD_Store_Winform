using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace shoplo
{
    public partial class UC_Sta : UserControl
    {
        public UC_Sta()
        {
            InitializeComponent();
        }

        // TAB 1: Thống kê số lượng nhập
        private void LoadImportStatistics()
        {
            string query = @"
                SELECT 
                    P.ProductCode,
                    P.ProductName,
                    SUM(I.QuantityImported) AS TotalImported
                FROM Products P
                JOIN ProductImports I ON P.ProductCode = I.ProductCode
                GROUP BY P.ProductCode, P.ProductName
                ORDER BY P.ProductCode;";

            SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvImport.DataSource = dt;

            chartImport.DataSource = dt;
            chartImport.Series.Clear();
            Series series = new Series("TotalImported")
            {
                XValueMember = "ProductName",
                YValueMembers = "TotalImported",
                ChartType = SeriesChartType.Column
            };
            chartImport.Series.Add(series);
            chartImport.DataBind();
        }

        // TAB 2: Thống kê doanh thu theo thời gian
        private void LoadRevenueStatistics(DateTime fromDate, DateTime toDate)
        {
            string query = @"
                SELECT 
                    CAST(O.OrderDate AS DATE) AS [Date],
                    SUM(D.QuantitySold * D.UnitPrice) AS Revenue
                FROM SalesOrders O
                JOIN SalesOrderDetails D ON O.OrderID = D.OrderID
                WHERE O.OrderDate BETWEEN @FromDate AND @ToDate
                GROUP BY CAST(O.OrderDate AS DATE)
                ORDER BY [Date];";

            SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@FromDate", fromDate);
            cmd.Parameters.AddWithValue("@ToDate", toDate);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvRevenue.DataSource = dt;

            chartRevenue.DataSource = dt;
            chartRevenue.Series.Clear();
            Series series = new Series("Revenue")
            {
                XValueMember = "Date",
                YValueMembers = "Revenue",
                ChartType = SeriesChartType.Line
            };
            chartRevenue.Series.Add(series);
            chartRevenue.DataBind();
        }

        // TAB 3.1: Thống kê lợi nhuận theo sản phẩm
        private void LoadProfitByProduct()
        {
            string query = @"
                SELECT 
                    P.ProductCode,
                    P.ProductName,
                    SUM(D.QuantitySold) AS QuantitySold,
                    SUM(D.QuantitySold * D.UnitPrice) AS Revenue,
                    SUM(D.QuantitySold * P.CostPrice) AS Cost,
                    SUM(D.QuantitySold * D.UnitPrice - D.QuantitySold * P.CostPrice) AS Profit
                FROM SalesOrderDetails D
                JOIN Products P ON D.ProductCode = P.ProductCode
                GROUP BY P.ProductCode, P.ProductName
                ORDER BY Profit DESC;";

            SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvProfitByProduct.DataSource = dt;

            chartProfitByProduct.DataSource = dt;
            chartProfitByProduct.Series.Clear();
            Series series = new Series("Profit")
            {
                XValueMember = "ProductName",
                YValueMembers = "Profit",
                ChartType = SeriesChartType.Column
            };
            chartProfitByProduct.Series.Add(series);
            chartProfitByProduct.DataBind();
        }

        // TAB 3.2: Thống kê lợi nhuận theo nhân viên
        private void LoadProfitByEmployee()
        {
            string query = @"
                SELECT 
                    E.EmployeeID,
                    E.EmployeeName,
                    SUM(D.QuantitySold * D.UnitPrice) AS Revenue,
                    SUM(D.QuantitySold * P.CostPrice) AS Cost,
                    SUM(D.QuantitySold * D.UnitPrice - D.QuantitySold * P.CostPrice) AS Profit
                FROM SalesOrders O
                JOIN Employees E ON O.EmployeeID = E.EmployeeID
                JOIN SalesOrderDetails D ON O.OrderID = D.OrderID
                JOIN Products P ON D.ProductCode = P.ProductCode
                GROUP BY E.EmployeeID, E.EmployeeName
                ORDER BY Profit DESC;";

            SqlConnection connection = new SqlConnection("Data Source=HUUDAN;Initial Catalog=HDStore;Integrated Security=True");
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvProfitByEmployee.DataSource = dt;

            chartProfitByEmployee.DataSource = dt;
            chartProfitByEmployee.Series.Clear();
            Series series = new Series("Profit")
            {
                XValueMember = "EmployeeName",
                YValueMembers = "Profit",
                ChartType = SeriesChartType.Pie
            };
            chartProfitByEmployee.Series.Add(series);
            chartProfitByEmployee.DataBind();
        }

        // Gắn vào sự kiện khi người dùng nhấn nút
        private void btnLoadImport_Click(object sender, EventArgs e)
        {
            LoadImportStatistics();
        }

        private void btnRevenue_Click(object sender, EventArgs e)
        {
            LoadRevenueStatistics(dateFrom.Value.Date, dateTo.Value.Date);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dgvImport.DataSource = null;
            chartImport.Series.Clear();
        }

        private void btnRe_Click(object sender, EventArgs e)
        {
            dgvRevenue.DataSource = null;
            chartRevenue.Series.Clear();
            dateFrom.Value = DateTime.Now.AddMonths(-1); // hoặc thời gian mặc định
            dateTo.Value = DateTime.Now;
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            dgvProfitByProduct.DataSource = null;
            chartProfitByProduct.Series.Clear();
            dgvProfitByProduct.Visible = false;
            chartProfitByProduct.Visible = false;

            dgvProfitByEmployee.DataSource = null;
            chartProfitByEmployee.Series.Clear();
            dgvProfitByEmployee.Visible = false;
            chartProfitByEmployee.Visible = false;

            rdoByProduct.Checked = false;
            rdoByEmployee.Checked = false;
            rdoAll.Checked = false;
        }

        private void btnShowProfit_Click(object sender, EventArgs e)
        {
            if (rdoByProduct.Checked)
            {
                LoadProfitByProduct();
                dgvProfitByProduct.Visible = true;
                chartProfitByProduct.Visible = true;
                dgvProfitByEmployee.Visible = false;
                chartProfitByEmployee.Visible = false;
            }
            else if (rdoByEmployee.Checked)
            {
                LoadProfitByEmployee();
                dgvProfitByEmployee.Visible = true;
                chartProfitByEmployee.Visible = true;
                dgvProfitByProduct.Visible = false;
                chartProfitByProduct.Visible = false;
            }
            else if (rdoAll.Checked)
            {
                LoadProfitByProduct();
                LoadProfitByEmployee();
                dgvProfitByProduct.Visible = true;
                chartProfitByProduct.Visible = true;
                dgvProfitByEmployee.Visible = true;
                chartProfitByEmployee.Visible = true;
            }
        }
    }
}
