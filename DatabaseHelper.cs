using System;
using System.Data.SqlClient;

public static class DatabaseHelper
{
    // ✅ Put your connection string here only once
    private static string connectionString =
        @"Data Source=REDFLAG;Initial Catalog=RecordManagement;Integrated Security=True;TrustServerCertificate=True";

    public static string ConnectionString { get; internal set; }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}
