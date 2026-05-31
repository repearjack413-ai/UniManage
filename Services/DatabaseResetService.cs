using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Text;

namespace UniManage.Services;

public class DatabaseResetService : IDatabaseResetService
{
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;

    public DatabaseResetService(IConfiguration configuration, IHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public async Task ResetAsync()
    {
        var scriptPath = Path.Combine(_environment.ContentRootPath, "DatabaseScripts", "ResetDatabase.sql");
        if (!File.Exists(scriptPath))
        {
            throw new FileNotFoundException($"Database reset script was not found at '{scriptPath}'.");
        }

        var script = await File.ReadAllTextAsync(scriptPath, Encoding.UTF8);
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DefaultConnection is not configured.");
        }

        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        };

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandTimeout = 120;
        command.CommandText = script;
        await command.ExecuteNonQueryAsync();
    }
}
