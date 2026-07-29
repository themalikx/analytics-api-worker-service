using System.Net;
using System.Net.Sockets;
using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;

namespace ApiTrackingWorker;

public interface IClickHouseInserter
{
    Task InsertBatchAsync(IReadOnlyCollection<ApiHitEvent> events, CancellationToken ct);
}

/// <summary>
/// Writes a batch of events to api_tracking.api_hits using ClickHouseBulkCopy,
/// which handles the columnar batching/streaming itself - no manual INSERT
/// statement building here.
/// event_time and request_id are left out of the column list on purpose:
/// the table defines DEFAULT expressions for both (now64(3) / generateUUIDv4()),
/// so ClickHouse fills them in server-side.
/// </summary>
public sealed class ClickHouseInserter : IClickHouseInserter
{
    private static readonly string[] Columns =
    [
        "store_id", "customer_id", "customer_email", "customer_role", "is_guest",
        "session_id", "http_method", "endpoint", "controller", "action_name",
        "query_string", "status_code", "response_time_ms", "request_bytes",
        "response_bytes", "api_key_id", "client_app", "error_message",
        "ip_address", "user_agent", "referer", "country_code", "country_name",
        "region", "city", "latitude", "longitude"
    ];

    private readonly string _connectionString;
    private readonly ILogger<ClickHouseInserter> _logger;

    public ClickHouseInserter(IConfiguration config, ILogger<ClickHouseInserter> logger)
    {
        _connectionString = config.GetConnectionString("ClickHouse")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:ClickHouse");
        _logger = logger;
    }

    public async Task InsertBatchAsync(IReadOnlyCollection<ApiHitEvent> events, CancellationToken ct)
    {
        if (events.Count == 0)
        {
            return;
        }

        await using var connection = new ClickHouseConnection(_connectionString);
        await connection.OpenAsync(ct);

        using var bulkCopy = new ClickHouseBulkCopy(connection)
        {
            DestinationTableName = "api_tracking.api_hits",
            ColumnNames = Columns,
            BatchSize = events.Count
        };

        await bulkCopy.InitAsync();

        var rows = events.Select(e => new object[]
        {
            e.StoreId,
            e.CustomerId,
            e.CustomerEmail,
            e.CustomerRole,
            (byte)(e.IsGuest ? 1 : 0),
            e.SessionId,
            e.HttpMethod,
            e.Endpoint,
            e.Controller,
            e.ActionName,
            e.QueryString,
            e.StatusCode,
            e.ResponseTimeMs,
            e.RequestBytes,
            e.ResponseBytes,
            e.ApiKeyId,
            e.ClientApp,
            e.ErrorMessage,
            ToIPv6(e.IpAddress),
            e.UserAgent,
            e.Referer,
            e.CountryCode,
            e.CountryName,
            e.Region,
            e.City,
            e.Latitude,
            e.Longitude
        });

        await bulkCopy.WriteToServerAsync(rows, ct);

        _logger.LogInformation("Inserted {Count} rows into api_tracking.api_hits", events.Count);
    }

    private static IPAddress ToIPv6(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip) || !IPAddress.TryParse(ip, out var addr))
        {
            return IPAddress.Parse("::");
        }

        return addr.AddressFamily == AddressFamily.InterNetwork ? addr.MapToIPv6() : addr;
    }
}
