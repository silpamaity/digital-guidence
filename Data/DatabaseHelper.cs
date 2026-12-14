using System.Data;
using Microsoft.Data.SqlClient;

namespace DigitalGuidance.Data;

// Runs parameterized SQL commands against the configured SQL Server database.
public sealed class DatabaseHelper
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseHelper> _logger;

    public DatabaseHelper(IConfiguration configuration, ILogger<DatabaseHelper> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        _logger = logger;
    }

    public int ExecuteNonQuery(string sql, SqlParameter[] parameters)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database write failed.");
            throw;
        }
    }

    public object? ExecuteScalar(string sql, SqlParameter[] parameters)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteScalar();
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database scalar query failed.");
            throw;
        }
    }

    public DataTable GetDataTable(string sql, SqlParameter[] parameters)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database query failed.");
            throw;
        }
    }

    // Returns buffered results so callers never hold a connection open.
    public DataTable ExecuteReader(string sql, SqlParameter[] parameters) => GetDataTable(sql, parameters);
}
