using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace adonet1.QueryUtils
{
    public class CustomersFilter
    {
        public string FirstNameSearch { get; set; } = "";
        public string LastNameSearch { get; set; } = "";
        public string PhoneSearch { get; set; } = "";

        private List<NpgsqlParameter> _parameters = new List<NpgsqlParameter>();

        public CustomersFilter() { }

        public string WhereClause
        {
            get
            {
                _parameters.Clear();
                if (string.IsNullOrEmpty(FirstNameSearch) && string.IsNullOrEmpty(LastNameSearch) && string.IsNullOrEmpty(PhoneSearch))
                    return "";

                var sb = new StringBuilder();
                if (!string.IsNullOrEmpty(FirstNameSearch))
                {
                    sb.Append("first_nm LIKE @firstnamesearch");
                    _parameters.Add(new NpgsqlParameter("@firstnamesearch", $"%{FirstNameSearch}%"));
                }
                if (!string.IsNullOrEmpty(LastNameSearch))
                {
                    if (sb.Length > 0) sb.Append(" AND ");
                    sb.Append("last_nm LIKE @lastnamesearch");
                    _parameters.Add(new NpgsqlParameter("@lastnamesearch", $"%{LastNameSearch}%"));
                }
                if (!string.IsNullOrEmpty(PhoneSearch))
                {
                    if (sb.Length > 0) sb.Append(" AND ");
                    sb.Append("phone LIKE @phonesearch");
                    _parameters.Add(new NpgsqlParameter("@phonesearch", $"%{PhoneSearch}%"));
                }
                return "WHERE " + sb.ToString();
            }
        }

        public IReadOnlyList<NpgsqlParameter> Parameters => _parameters.AsReadOnly();
    }
}
