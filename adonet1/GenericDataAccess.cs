using adonet1.models;
using Npgsql;
using System.Collections.Generic;
using System.Data;

namespace adonet1
{
    /// <summary>
    /// Generic data access class pattern. Common DB related functionality is encaptulated here
    /// 
    /// 11c Generic Data Access: Reusable data access patterns
    /// </summary>
    public class GenericDataAccess
    {
        string _connectionString;
        public GenericDataAccess(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Generic method to run a SQL SELECT statement that returns a DataSet.
        /// Only input parameters.
        /// 
        /// 11a Generic Data Access: Parameterized generic methods for any SQL
        /// 11b Generic Data Access: Generic parameter collections
        /// </summary>
        /// <param name="SelectSQL"></param>
        /// <param name="sqlParams"></param>
        /// <returns>DataSet</returns>
        public DataSet ExecuteSelectSQL(string SelectSQL, GenericSQLParams sqlParams)
        {
            var dataSet = new DataSet();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                var command = new NpgsqlCommand(SelectSQL, connection);
                foreach (var param in sqlParams.Keys)
                {
                    command.Parameters.AddWithValue(param, sqlParams[param]);
                }
                var adapter = new NpgsqlDataAdapter(command);
                adapter.Fill(dataSet);
            }
            return dataSet;
        }

        /// <summary>
        /// Invokes a PostgreSQL function that returns a result set.
        /// Builds a parameterized SELECT * FROM function_name($1, $2, ...) call.
        /// 
        /// 5a  Stored Procedures: Function call via CommandType.Text
        /// 11a Generic Data Access: Parameterized generic methods for any SQL
        /// 11b Generic Data Access: Generic parameter collections
        /// </summary>
        /// <param name="storedProcedure"></param>
        /// <param name="sqlParams"></param>
        /// <returns></returns>
        public DataSet ExecuteSelectSP(string storedProcedure, GenericSQLParams sqlParams)
        {
            var dataSet = new DataSet();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                // Build parameterized function call: SELECT * FROM proc_name($1, $2, ...)
                var paramPlaceholders = new List<string>();
                int idx = 1;
                foreach (var param in sqlParams.Keys)
                {
                    paramPlaceholders.Add($"${idx++}");
                }
                var sql = $"SELECT * FROM {storedProcedure}({string.Join(", ", paramPlaceholders)})";
                var command = new NpgsqlCommand(sql, connection);
                command.CommandType = CommandType.Text;
                foreach (var param in sqlParams.Keys)
                {
                    command.Parameters.Add(new NpgsqlParameter { Value = sqlParams[param] ?? (object)System.DBNull.Value });
                }
                var adapter = new NpgsqlDataAdapter(command);
                adapter.Fill(dataSet);
            }
            return dataSet;
        }

        /// <summary>
        /// Run a SQL statement using ExecuteNonQuery
        /// 
        /// 11a Generic Data Access: Parameterized generic methods for any SQL
        /// 11b Generic Data Access: Generic parameter collections
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqlParams"></param>
        /// <returns></returns>
        public int ExecuteNonQuerySQL(string sql, GenericSQLParams sqlParams)
        {
            int numRowsAffected = 0;
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                var command = new NpgsqlCommand(sql, connection);
                foreach (var param in sqlParams.Keys)
                {
                    command.Parameters.AddWithValue(param, sqlParams[param]);
                }
                connection.Open();
                numRowsAffected = command.ExecuteNonQuery();
            }
            return numRowsAffected;
        }

        /// <summary>
        /// Invokes a PostgreSQL function using ExecuteNonQuery.
        /// Builds a parameterized SELECT * FROM function_name($1, $2, ...) call.
        /// 
        /// 5a  Stored Procedures: Function call via CommandType.Text
        /// 11b Generic Data Access: Generic parameter collections
        /// </summary>
        /// <param name="storedProcedure"></param>
        /// <param name="sqlParams"></param>
        /// <returns></returns>
        public int ExecuteNonQuerySP(string storedProcedure, GenericSQLParams sqlParams)
        {
            int numRowsAffected = 0;
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                var paramPlaceholders = new List<string>();
                int idx = 1;
                foreach (var param in sqlParams.Keys)
                {
                    paramPlaceholders.Add($"${idx++}");
                }
                var sql = $"SELECT * FROM {storedProcedure}({string.Join(", ", paramPlaceholders)})";
                var command = new NpgsqlCommand(sql, connection);
                command.CommandType = CommandType.Text;
                foreach (var param in sqlParams.Keys)
                {
                    command.Parameters.Add(new NpgsqlParameter { Value = sqlParams[param] ?? (object)System.DBNull.Value });
                }
                connection.Open();

                // Returns the number of rows affected
                numRowsAffected = command.ExecuteNonQuery();
            }
            return numRowsAffected;
        }
    }
}
