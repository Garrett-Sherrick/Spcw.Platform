using Npgsql;
using Serilog;
using Spcw.Platform.Api.Core.Models;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

string dbConnectionString = Environment.GetEnvironmentVariable("SPCW_DB_CONNECTION_STRING")
    ?? throw new InvalidOperationException("CRITICAL: SPCW_DB_CONNECTION_STRING environment variable is missing. Aborting host bootup.");

builder.Services.AddSingleton<IDbConnection>(_ => new NpgsqlConnection(dbConnectionString));

var app = builder.Build();

app.MapPost("/api/v1/audit-events", async (AuditEvent auditEvent, IDbConnection dbConnection, ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(auditEvent.SourceSystem) || string.IsNullOrWhiteSpace(auditEvent.EventType))
    {
        logger.LogWarning("Rejected malformed audit event submission from Actor {ActorId}", auditEvent.ActorId);
        return Results.BadRequest("Invalid payload metrics: SourceSystem and EventType are required fields.");
    }

    const string commandText = """
        INSERT INTO platform_audit_logs (event_id, source_system, event_type, timestamp_utc, actor_id, payload_json)
        VALUES (@EventId, @SourceSystem, @EventType, @TimestampUtc, @ActorId, CAST(@PayloadJson AS jsonb));
        """;

    try
    {
        if (dbConnection.State != ConnectionState.Open)
        {
            if (dbConnection is NpgsqlConnection npgsqlConn)
            {
                await npgsqlConn.OpenAsync();
            }
        }

        using var command = dbConnection.CreateCommand();
        command.CommandText = commandText;

        AddParameter(command, "@EventId", auditEvent.EventId, DbType.Guid);
        AddParameter(command, "@SourceSystem", auditEvent.SourceSystem, DbType.String);
        AddParameter(command, "@EventType", auditEvent.EventType, DbType.String);
        AddParameter(command, "@TimestampUtc", auditEvent.TimestampUtc == default ? DateTime.UtcNow : auditEvent.TimestampUtc, DbType.DateTime);
        AddParameter(command, "@ActorId", auditEvent.ActorId, DbType.String);
        AddParameter(command, "@PayloadJson", auditEvent.PayloadJson, DbType.String);

        await ((System.Data.Common.DbCommand)command).ExecuteNonQueryAsync();

        logger.LogInformation("Successfully persisted secure audit event {EventId} for system {SourceSystem}", auditEvent.EventId, auditEvent.SourceSystem);
        return Results.Accepted($"/api/v1/audit-events/{auditEvent.EventId}", auditEvent);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database write failure for transaction event {EventId}", auditEvent.EventId);
        return Results.StatusCode(500);
    }
});

app.Run();

static void AddParameter(IDbCommand command, string name, object value, DbType type)
{
    var parameter = command.CreateParameter();
    parameter.ParameterName = name;
    parameter.Value = value ?? DBNull.Value;
    parameter.DbType = type;
    command.Parameters.Add(parameter);
}

public partial class Program { }