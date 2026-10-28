using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Tiny helper around ADO.NET. EVERY query in LexiLearn goes through here and uses
/// parameters (@name) - never string concatenation - which blocks SQL injection.
/// </summary>
public static class Db
{
    public static string ConnectionString
    {
        get { return ConfigurationManager.ConnectionStrings["LexiLearnDb"].ConnectionString; }
    }

    /// <summary>Creates a SQL parameter; a null value becomes SQL NULL.</summary>
    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value == null ? (object)DBNull.Value : value);
    }

    /// <summary>Runs a SELECT and returns all rows.</summary>
    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            DataTable table = new DataTable();
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }
            return table;
        }
    }

    /// <summary>Runs INSERT / UPDATE / DELETE and returns the number of rows changed.</summary>
    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        return Execute(ConnectionString, sql, 30, parameters);
    }

    public static int Execute(string connectionString, string sql, int timeoutSeconds, params SqlParameter[] parameters)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.CommandTimeout = timeoutSeconds;
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    /// <summary>Runs a query and returns the first column of the first row (or null).</summary>
    public static object Scalar(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            con.Open();
            object result = cmd.ExecuteScalar();
            return result == DBNull.Value ? null : result;
        }
    }
}
