using Microsoft.Data.SqlClient;
using System.Data;

namespace MultiAzureSql.McpServer;

public class DatabaseManager
{
    private readonly Dictionary<string, string> _dbMap = new();

    public DatabaseManager()
    {
        string db1Name = Environment.GetEnvironmentVariable("AZURESQL_DB1_NAME")!;
        string db2Name = Environment.GetEnvironmentVariable("AZURESQL_DB2_NAME")!;
        

        string db1Conn = Environment.GetEnvironmentVariable("AZURESQL_DB1_CONN")!;
        string db2Conn = Environment.GetEnvironmentVariable("AZURESQL_DB2_CONN")!;
       

        _dbMap[db1Name] = db1Conn;
        _dbMap[db2Name] = db2Conn;
      
    }

    public IReadOnlyDictionary<string, string> GetDatabases() => _dbMap;

    public async Task<DataTable> ExecuteQueryAsync(string dbName, string sql)
    {
        if (!_dbMap.ContainsKey(dbName))
            throw new Exception($"Unknown DB '{dbName}'");

        using var conn = new SqlConnection(_dbMap[dbName]);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(sql, conn);
        using var reader = await cmd.ExecuteReaderAsync();

        var table = new DataTable();
        table.Load(reader);

        return table;
    }
}
