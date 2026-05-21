using System.Data.SqlClient;

namespace SchoolLibraryManager.Database;

public static class DatabaseInitializer
{
    public static void EnsureDatabase()
    {
        try
        {
            using SqlConnection master = new(DbConnection.MasterConnectionString);
            master.Open();
            using SqlCommand createDb = new($"""
                IF DB_ID('{DbConnection.DatabaseName}') IS NULL
                BEGIN
                    CREATE DATABASE [{DbConnection.DatabaseName}]
                END
                """, master);
            createDb.ExecuteNonQuery();

            using SqlConnection db = DbConnection.GetConnection();
            db.Open();
            using SqlCommand schema = new(DatabaseScripts.SchemaSql, db);
            schema.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unable to initialize the database. Make sure SQL Server LocalDB is installed.\n\n" + ex.Message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
