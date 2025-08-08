using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shoplo
{
    internal class Filter_function
    {
        private readonly string _connectionString;

        public Filter_function(string connectionString)
        {
            _connectionString = connectionString;
        }
        public DataTable FilterProducts(
            string code = null,
            string id = null,
            string name = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            DateTime? minDate = null,
            DateTime? maxDate = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                var queryBuilder = new StringBuilder(@"
                    SELECT * FROM vw_ProductInformations
                    WHERE 1=1
                ");

                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    queryBuilder.Append(" AND LOWER(ProductName) LIKE @name");
                    parameters.Add(new SqlParameter("@name", "%" + name.ToLower() + "%"));
                }
                if (minPrice.HasValue)
                {
                    queryBuilder.Append(" AND SellingPrice >= @minPrice");
                    parameters.Add(new SqlParameter("@minPrice", minPrice.Value));
                }
                if (maxPrice.HasValue)
                {
                    queryBuilder.Append(" AND SellingPrice <= @maxPrice");
                    parameters.Add(new SqlParameter("@maxPrice", maxPrice.Value));
                }
                if (minDate.HasValue)
                {
                    queryBuilder.Append(" AND CreatedDate >= @minDate");
                    parameters.Add(new SqlParameter("@minDate", minDate.Value));
                }
                if (maxDate.HasValue)
                {
                    queryBuilder.Append(" AND CreatedDate <= @maxDate");
                    parameters.Add(new SqlParameter("@maxDate", maxDate.Value));
                }

                using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable FilterCustomers(
            string name = null,
            string phone = null,
            string address = null,
            string productName = null,
            DateTime? minDate = null,
            DateTime? maxDate = null)

        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                var queryBuilder = new StringBuilder(@"
                    SELECT * FROM vw_CustomerOrdersDetails
                    WHERE 1=1
                ");
                var parameters = new List<SqlParameter>();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    queryBuilder.Append(" AND LOWER(CustomerName) LIKE @name");
                    parameters.Add(new SqlParameter("@name", "%" + name.ToLower() + "%"));
                }
                if (!string.IsNullOrWhiteSpace(phone))
                {
                    queryBuilder.Append(" AND LOWER(PhoneNumber) LIKE @phone");
                    parameters.Add(new SqlParameter("@phone", "%" + phone.ToLower() + "%"));
                }
                if (!string.IsNullOrWhiteSpace(address))
                {
                    queryBuilder.Append(" AND LOWER(Address) LIKE @address");
                    parameters.Add(new SqlParameter("@address", "%" + address.ToLower() + "%"));
                }
                if (!string.IsNullOrWhiteSpace(productName))
                {
                    queryBuilder.Append(" AND LOWER(ProductName) LIKE @productName");
                    parameters.Add(new SqlParameter("@productName", "%" + productName.ToLower() + "%"));
                }
                if (minDate.HasValue)
                {
                    queryBuilder.Append(" AND CreatedDate >= @minDate");
                    parameters.Add(new SqlParameter("@minDate", minDate.Value));
                }
                if (maxDate.HasValue)
                {
                    queryBuilder.Append(" AND CreatedDate <= @maxDate");
                    parameters.Add(new SqlParameter("@maxDate", maxDate.Value));
                }
                using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable FilterEmployees(
            string name = null,
            string position = null,
            string role = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                var queryBuilder = new StringBuilder(@"
                    SELECT * FROM vw_EmployeeInformations
                    WHERE 1=1
                ");
                var parameters = new List<SqlParameter>();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    queryBuilder.Append(" AND LOWER(EmployeeName) LIKE @name");
                    parameters.Add(new SqlParameter("@name", "%" + name.ToLower() + "%"));
                }
                if (!string.IsNullOrWhiteSpace(position))
                {
                    queryBuilder.Append(" AND LOWER(Position) LIKE @position");
                    parameters.Add(new SqlParameter("@position", "%" + position.ToLower() + "%"));
                }
                if (!string.IsNullOrWhiteSpace(role))
                {
                    queryBuilder.Append(" AND LOWER(Role) LIKE @role");
                    parameters.Add(new SqlParameter("@role", "%" + role.ToLower() + "%"));
                }
                using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
