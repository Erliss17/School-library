using System.Data;
using System.Data.SqlClient;

namespace SchoolLibraryManager.Database;

public static class DbConnection
{
    public const string DatabaseName = "SchoolLibraryDB";
    public static readonly string MasterConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";
    public static readonly string ConnectionString = $@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog={DatabaseName};Integrated Security=True;TrustServerCertificate=True";

    public static SqlConnection GetConnection() => new(ConnectionString);

    public static DataTable GetDataTable(string query, params SqlParameter[] parameters)
    {
        DataTable table = new();
        try
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new(query, connection);
            if (parameters.Length > 0) command.Parameters.AddRange(parameters);
            using SqlDataAdapter adapter = new(command);
            adapter.Fill(table);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database read error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return table;
    }

    public static int Execute(string query, params SqlParameter[] parameters)
    {
        try
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new(query, connection);
            if (parameters.Length > 0) command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database write error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return -1;
        }
    }

    public static object? Scalar(string query, params SqlParameter[] parameters)
    {
        try
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new(query, connection);
            if (parameters.Length > 0) command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteScalar();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database scalar error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
    }
}
