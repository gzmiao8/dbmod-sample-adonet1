using adonet1.models;
using Npgsql;
using NpgsqlTypes;
using System.Data;
using System.Linq;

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
        /// Runs a SELECT SQL statement and returns the results as a DataSet.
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
        /// Calls a stored procedure and returns the results as a DataSet.
        /// Uses CALL + REFCURSOR pattern for PostgreSQL procedures that return result sets.
        /// 
        /// 5a  Stored Procedures: CommandType.StoredProcedure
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
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    // Build CALL statement with named parameters plus the refcursor output
                    var paramList = string.Join(", ", sqlParams.Keys) + ", @p_result_cursor";
                    var command = new NpgsqlCommand($"CALL {storedProcedure}({paramList})", connection, transaction);

                    foreach (var param in sqlParams.Keys)
                    {
                        command.Parameters.AddWithValue(param, sqlParams[param]);
                    }
                    command.Parameters.Add(new NpgsqlParameter("@p_result_cursor", NpgsqlDbType.Refcursor)
                    {
                        Direction = ParameterDirection.InputOutput,
                        Value = "result_cursor"
                    });

                    command.ExecuteNonQuery();
                    var cursorName = (string)command.Parameters["@p_result_cursor"].Value;

                    var fetchCommand = new NpgsqlCommand($"FETCH ALL FROM \"{cursorName}\"", connection, transaction);
                    var adapter = new NpgsqlDataAdapter(fetchCommand);
                    adapter.Fill(dataSet);

                    transaction.Commit();
                }
            }
            return dataSet;
        }

        /// <summary>
        /// Runs a non-query SQL statement (INSERT/UPDATE/DELETE) and returns rows affected.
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
        /// Calls a stored procedure using ExecuteNonQuery and returns rows affected.
        /// 
        /// 5a  Stored Procedures: CommandType.StoredProcedure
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
                // Build explicit CALL statement — PostgreSQL procedures require CALL, not CommandType.StoredProcedure
                var paramList = string.Join(", ", sqlParams.Keys);
                var callSql = string.IsNullOrEmpty(paramList)
                    ? $"CALL {storedProcedure}()"
                    : $"CALL {storedProcedure}({paramList})";

                var command = new NpgsqlCommand(callSql, connection);
                foreach (var param in sqlParams.Keys)
                {
                    command.Parameters.AddWithValue(param, sqlParams[param]);
                }
                connection.Open();

                // ExecuteNonQuery returns -1 for CALL statements in PostgreSQL; use 1 to indicate success
                command.ExecuteNonQuery();
                numRowsAffected = 1;
            }
            return numRowsAffected;
        }
    }
}
