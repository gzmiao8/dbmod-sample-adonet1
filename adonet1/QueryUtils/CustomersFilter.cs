using System;
using System.Collections.Generic;

namespace adonet1.QueryUtils
{
    public class CustomersFilter
    {
        public string FirstNameSearch { get; set; } = "";
        public string LastNameSearch { get; set; } = "";
        public string PhoneSearch { get; set; } = "";

        public CustomersFilter() { }

        /// <summary>
        /// Returns a parameterized WHERE clause using PostgreSQL positional parameters ($1, $2, ...)
        /// and the corresponding parameter values, starting at the given parameter index.
        /// </summary>
        public (string WhereClause, List<object> Values) BuildWhereClause(int startParamIndex = 1)
        {
            var conditions = new List<string>();
            var values = new List<object>();
            int paramIndex = startParamIndex;

            if (!string.IsNullOrEmpty(FirstNameSearch))
            {
                conditions.Add($"first_nm LIKE ${paramIndex++}");
                values.Add($"%{FirstNameSearch}%");
            }
            if (!string.IsNullOrEmpty(LastNameSearch))
            {
                conditions.Add($"last_nm LIKE ${paramIndex++}");
                values.Add($"%{LastNameSearch}%");
            }
            if (!string.IsNullOrEmpty(PhoneSearch))
            {
                conditions.Add($"phone LIKE ${paramIndex++}");
                values.Add($"%{PhoneSearch}%");
            }

            string whereClause = conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : "";

            return (whereClause, values);
        }
    }
}
