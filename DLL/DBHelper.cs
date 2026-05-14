using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DLL
{
    public static class DBHelper
    {
        private static readonly string connStr = ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString;

        /// <summary>
        /// Executes a stored procedure that does not return results (INSERT/UPDATE/DELETE).
        /// Returns number of rows affected.
        /// </summary>
      // -----------------------------
        // 1. Functions WITH CommandType
        // -----------------------------

        public static int ExecuteNonQuery(CommandType commandType, string commandText, List<SqlParameter> parameters = null)
        {
            int rowsAffected = 0;   
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            return rowsAffected;
        }

        public static object ExecuteScalar(CommandType commandType, string commandText, List<SqlParameter> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static DataTable ExecuteDataTable(CommandType commandType, string commandText, List<SqlParameter> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataSet ExecuteDataSet(CommandType commandType, string commandText, List<SqlParameter> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public static SqlDataReader ExecuteReader(CommandType commandType, string commandText, List<SqlParameter> parameters = null)
        {
            SqlConnection conn = new SqlConnection(connStr);
            SqlCommand cmd = new SqlCommand(commandText, conn)
            {
                CommandType = commandType
            };

            if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

            conn.Open();
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }

        public static void ExecuteWithOutput(CommandType commandType, string commandText, List<SqlParameter> parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

                conn.Open();
                cmd.ExecuteNonQuery();
                // Output parameters are automatically populated
            }
        }

        // -----------------------------
        // 2. Functions WITHOUT CommandType (defaults to StoredProcedure)
        // -----------------------------

        public static int ExecuteNonQuery(string commandText, List<SqlParameter> parameters = null)
            => ExecuteNonQuery(CommandType.StoredProcedure, commandText, parameters);

        public static object ExecuteScalar(string commandText, List<SqlParameter> parameters = null)
            => ExecuteScalar(CommandType.StoredProcedure, commandText, parameters);

        public static DataTable ExecuteDataTable(string commandText, List<SqlParameter> parameters = null)
            => ExecuteDataTable(CommandType.StoredProcedure, commandText, parameters);

        public static DataSet ExecuteDataSet(string commandText, List<SqlParameter> parameters = null)
            => ExecuteDataSet(CommandType.StoredProcedure, commandText, parameters);

        public static SqlDataReader ExecuteReader(string commandText, List<SqlParameter> parameters = null)
            => ExecuteReader(CommandType.StoredProcedure, commandText, parameters);

        public static void ExecuteWithOutput(string commandText, List<SqlParameter> parameters)
            => ExecuteWithOutput(CommandType.StoredProcedure, commandText, parameters);
    }


}
