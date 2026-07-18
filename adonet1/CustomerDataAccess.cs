using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;
using adonet1.models;
using adonet1.QueryUtils;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace adonet1
{
    /// <summary>
    /// Customer Data Access class
    /// 1.a - Connection Management: NpgsqlConnection with connection strings from configuration
    /// </summary>
    public class CustomerDataAccess
    {
        private readonly string connectionString = ConfigHelper.GetConfiguration().GetConnectionString("DefaultConnection");

        /// <summary>
        /// This is a common access pattern to insert a row into the DB.
        /// 
        /// 1b Connection Management: Using statements for proper disposal
        /// 2a Command Execution: NpgsqlCommand with parameterized queries
        /// 2b Command Execution: ExecuteScalar() for single values
        /// 4a Parameter Handling: AddWithValue() for input parameters
        /// 6a Command Execution: String concatenation with + operator
        /// </summary>
        /// <param name="cust"></param>
        /// <returns></returns>
        public Customer InsertCustomerRecord(Customer cust)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                var command = new NpgsqlCommand(
                    "INSERT INTO tbl_customers (first_nm, last_nm, phone)" +
                    " VALUES (@FirstName, @LastName, @Phone)" +
                    " RETURNING cust_id",
                    connection);
                command.Parameters.AddWithValue("@FirstName", cust.FirstName);
                command.Parameters.AddWithValue("@LastName", cust.LastName);
                command.Parameters.AddWithValue("@Phone", cust.Phone);
                
                connection.Open();
                cust.CustomerId = (int)command.ExecuteScalar();
            }
            return cust;
        }

        /// <summary>
        /// Update customer record using parameterized SQL. 
        /// 
        /// 1b Connection Management: Using statements for proper disposal
        /// 2a Command Execution: NpgsqlCommand with parameterized queries
        /// 2c Command Execution: ExecuteNonQuery() for INSERT/UPDATE/DELETE
        /// 4a Parameter Handling: AddWithValue() for input parameters
        /// 6a Command Execution: String concatenation with + operator
        /// </summary>
        /// <param name="cust"></param>
        /// <returns></returns>
        public int UpdateCustomerRecord(Customer cust)
        {
            int numRowsAffected = 0;
            using (var connection = new NpgsqlConnection(connectionString))
            {
                var command = new NpgsqlCommand(
                    "UPDATE tbl_customers " +
                    "SET first_nm = @FirstName, " +
                    "    last_nm = @LastName, " +
                    "    phone = @Phone " +
                    "WHERE cust_id = @CustomerId",
                    connection);
                command.Parameters.AddWithValue("@FirstName", cust.FirstName);
                command.Parameters.AddWithValue("@LastName", cust.LastName);
                command.Parameters.AddWithValue("@Phone", cust.Phone);
                command.Parameters.AddWithValue("@CustomerId", cust.CustomerId);

                connection.Open();
                numRowsAffected = (int)command.ExecuteNonQuery();
            }
            return numRowsAffected;
        }

        /// <summary>
        /// Gets a customer record based on standard parameterized SQL
        /// 
        /// 1b Connection Management: Using statements for proper disposal
        /// 2a Command Execution: NpgsqlCommand with parameterized queries
        /// 3a - Data Retrieval: NpgsqlDataAdapter with DataTable/DataSet
        /// 3c - Data Retrieval: Manual column mapping from DataTable rows
        /// 4a Parameter Handling: AddWithValue() for input parameters
        /// </summary>
        /// <param name="CustomerId"></param>
        /// <returns></returns>
        public Customer GetCustomerById(int CustomerId)
        {
            Customer customer = null;
            using (var connection = new NpgsqlConnection(connectionString))
            {
                var command = new NpgsqlCommand(
                    "SELECT cust_id, first_nm, last_nm, phone FROM tbl_customers WHERE cust_id = @CustomerID",
                    connection);
                command.Parameters.AddWithValue("@CustomerId", CustomerId);
                var adapter = new NpgsqlDataAdapter(command);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);
                if (dataTable.Rows.Count > 0)
                {
                    customer = new Customer()
                    {
                        CustomerId = (int)dataTable.Rows[0]["cust_id"],
                        FirstName = (string)dataTable.Rows[0]["first_nm"],
                        LastName = (string)dataTable.Rows[0]["last_nm"],
                        Phone = (string)dataTable.Rows[0]["phone"]
                    };
                }
            }
            return customer;
        }

        /// <summary>
        /// This access patten uses SELECT *, and binds to the expected columns while iterating
        /// through the DataTable rows.
        /// It also uses a WHERE clause constructed in a helper method.
        /// 
        /// 1b Connection Management: Using statements for proper disposal
        /// 2a Command Execution: NpgsqlCommand with parameterized queries
        /// 3a Data Retrieval: NpgsqlDataAdapter with DataTable/DataSet
        /// 3c Data Retrieval: Manual column mapping from DataTable rows
        /// 6e Dynamic SQL Construction: C# interpolation of SQL strings
        /// 7b Fragmented SQL References: SQL parts scattered across multiple classes
        /// </summary>
        /// <param name="FirstNameSearch"></param>
        /// <param name="LastNameSearch"></param>
        /// <param name="PhoneSearch"></param>
        /// <returns></returns>
        public List<Customer> GetCustomerRecords(
            string FirstNameSearch,
            string LastNameSearch,
            string PhoneSearch)
        {
            var customers = new List<Customer>();

            // Create a search filter.
            var filter = new CustomersFilter()
            {
                FirstNameSearch = FirstNameSearch,
                LastNameSearch = LastNameSearch,
                PhoneSearch = PhoneSearch
            };

            using (var connection = new NpgsqlConnection(connectionString))
            {
                // filter.WhereClause has hard-coded columns from the database.
                var adapter = new NpgsqlDataAdapter($"SELECT * FROM tbl_customers {filter.WhereClause}", connection);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);
                for (int r = 0; r < dataTable.Rows.Count; r++)
                {
                    var c = new Customer()
                    {
                        CustomerId = (int)dataTable.Rows[r]["cust_id"],
                        FirstName = (string)dataTable.Rows[r]["first_nm"],
                        LastName = (string)dataTable.Rows[r]["last_nm"],
                        Phone = (string)dataTable.Rows[r]["phone"]
                    };
                    customers.Add(c);
                }
                return customers;
            }
        }

        /// <summary>
        /// This access pattern uses input and output parameters in a stored procedure, both of which
        /// may get changed by DMS.
        ///
        /// 1b Connection Management: Using statements for proper disposal
        /// 2a Command Execution: NpgsqlCommand with parameterized queries
        /// 4a Parameter Handling: AddWithValue() for input parameters
        /// 4b Parameter Handling: Output parameters with ParameterDirection.InputOutput
        /// </summary>
        /// <param name="CustomerId"></param>
        /// <returns></returns>
        public int DeleteCustomerById(int CustomerId)
        {
            int rowsDeleted = 0;
            using (var connection = new NpgsqlConnection(connectionString))
            {
                var command = new NpgsqlCommand("CALL proc_deletecustomerbyid(@cust_id, @deleted_count)",
                    connection);

                // These map to parameters in the stored procedure, which are
                // subject to change according to migration rules.
                command.Parameters.AddWithValue("@cust_id", CustomerId);
                var deletedCountParam = new NpgsqlParameter("@deleted_count", NpgsqlDbType.Integer)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = DBNull.Value
                };
                command.Parameters.Add(deletedCountParam);

                connection.Open();
                command.ExecuteNonQuery();
                rowsDeleted = (int)command.Parameters["@deleted_count"].Value;
            }
            return rowsDeleted;
        }
    }
}
