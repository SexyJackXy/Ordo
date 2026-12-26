using Microsoft.Data.SqlClient;

namespace DataManipulator;

public class ImportData
{
    private readonly string _connectionString;

    public ImportData(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Dictionary<string, object?>>> LoadVehiclesAsync()
    {
        var result = new List<Dictionary<string, object?>>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand("SELECT * FROM Vehicles;", connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            result.Add(row);
        }

        return result;
    }
}