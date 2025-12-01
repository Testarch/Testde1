using McpDotNet.Protocol.Transport;
using McpDotNet.Protocol.Types;
using McpDotNet.Server;
using MultiAzureSql.McpServer;
using System.Text.Json;

var dbManager = new DatabaseManager();
var handlers = new ToolHandlers(dbManager);

McpServerOptions options = new()
{
    ServerInfo = new() { Name = "MultiAzureSqlMcpServer", Version = "1.0.0" },
    Capabilities = new()
    {
        Tools = new()
        {
            ListToolsHandler = async (request, cancellationToken) =>
            {
                return new ListToolsResult()
                {
                    Tools =
                    [
                        new Tool()
                        {
                            Name = "list_databases",
                            Description = "List all available Azure SQL databases",
                            InputSchema = new JsonSchema()
                            {
                                Type = "object",
                                Properties = new Dictionary<string, JsonSchemaProperty>()
                            }
                        },
                        new Tool()
                        {
                            Name = "run_query",
                            Description = "Execute a SQL query on a specified Azure SQL database",
                            InputSchema = new JsonSchema()
                            {
                                Type = "object",
                                Properties = new Dictionary<string, JsonSchemaProperty>()
                                {
                                    ["database"] = new JsonSchemaProperty() 
                                    { 
                                        Type = "string", 
                                        Description = "Name of the database to query" 
                                    },
                                    ["query"] = new JsonSchemaProperty() 
                                    { 
                                        Type = "string", 
                                        Description = "SQL query to execute" 
                                    }
                                },
                                Required = ["database", "query"]
                            }
                        }
                    ]
                };
            },

            CallToolHandler = async (request, cancellationToken) =>
            {
                if (request.Params?.Name == "list_databases")
                {
                    var result = handlers.ListDatabases();
                    return new CallToolResponse()
                    {
                        Content = [new Content() { Text = result, Type = "text" }]
                    };
                }
                else if (request.Params?.Name == "run_query")
                {
                    if (request.Params.Arguments?.TryGetValue("database", out var database) is not true)
                    {
                        throw new McpServerException("Missing required argument 'database'");
                    }

                    if (request.Params.Arguments?.TryGetValue("query", out var query) is not true)
                    {
                        throw new McpServerException("Missing required argument 'query'");
                    }

                    var result = await handlers.RunQuery(database!.ToString()!, query!.ToString()!);
                    return new CallToolResponse()
                    {
                        Content = [new Content() { Text = result, Type = "text" }]
                    };
                }

                throw new McpServerException($"Unknown tool: '{request.Params?.Name}'");
            }
        }
    }
};

await using IMcpServer server = McpServerFactory.Create(new StdioServerTransport("MultiAzureSqlMcpServer"), options);

// MUST go to STDERR (stdout reserved for MCP JSON)
Console.Error.WriteLine("Multi-Azure SQL MCP server started…");

await server.StartAsync();

// Run until process is stopped by the client (parent process)
await Task.Delay(Timeout.Infinite);
