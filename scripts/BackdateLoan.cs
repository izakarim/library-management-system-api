#:package MySql.Data@9.7.0

using System.Text.Json;
using MySql.Data.MySqlClient;

var loanId = Environment.GetEnvironmentVariable("SMOKE_LOAN_ID")
    ?? throw new InvalidOperationException("SMOKE_LOAN_ID is required.");
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__LibraryDatabase");
if (string.IsNullOrWhiteSpace(connectionString))
{
    var settingsPath = Path.Combine(
        Directory.GetCurrentDirectory(), "src", "LibraryManagement.Api", "appsettings.json");
    using var settings = JsonDocument.Parse(File.ReadAllText(settingsPath));
    connectionString = settings.RootElement
        .GetProperty("ConnectionStrings")
        .GetProperty("LibraryDatabase")
        .GetString();
}
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("LibraryDatabase connection string is missing.");

await using var connection = new MySqlConnection(connectionString);
await connection.OpenAsync();
await using var command = connection.CreateCommand();
command.CommandText = "UPDATE Loans SET DueDate = UTC_TIMESTAMP() - INTERVAL 5 DAY WHERE Id = @loanId";
command.Parameters.AddWithValue("@loanId", loanId);
var changed = await command.ExecuteNonQueryAsync();
if (changed != 1) throw new InvalidOperationException($"Expected one loan row, updated {changed}.");

Console.WriteLine("Test loan due date moved five days into the past.");
