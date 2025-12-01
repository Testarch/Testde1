using System.Text.Json;

namespace MultiAzureSql.McpServer;

public class ToolHandlers
{
    private readonly DatabaseManager _db;

    public ToolHandlers(DatabaseManager db)
    {
        _db = db;
    }

    public string ListDatabases()
    {
        return JsonSerializer.Serialize(_db.GetDatabases().Keys);
    }

    public async Task<string> RunQuery(string dbName, string query)
    {
        var table = await _db.ExecuteQueryAsync(dbName, query);

        var result = new List<Dictionary<string, object>>();

        foreach (System.Data.DataRow row in table.Rows)
        {
            var dict = new Dictionary<string, object>();
            foreach (System.Data.DataColumn col in table.Columns)
                dict[col.ColumnName] = row[col];
            result.Add(dict);
        }

        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
}
