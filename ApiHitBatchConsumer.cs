using MassTransit;

namespace ApiTrackingWorker;

/// <summary>
/// MassTransit's Batch&lt;T&gt; consumer type does the batching for us
/// (message count + time window, configured in Program.cs) - this class
/// just forwards whatever batch it's handed to ClickHouse.
/// </summary>
public sealed class ApiHitBatchConsumer : IConsumer<Batch<ApiHitEvent>>
{
    private readonly IClickHouseInserter _inserter;
    private readonly ILogger<ApiHitBatchConsumer> _logger;

    public ApiHitBatchConsumer(IClickHouseInserter inserter, ILogger<ApiHitBatchConsumer> logger)
    {
        _inserter = inserter;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<Batch<ApiHitEvent>> context)
    {
        var events = context.Message.Select(m => m.Message).ToList();

        _logger.LogInformation("Received batch of {Count} api_hits events", events.Count);

        await _inserter.InsertBatchAsync(events, context.CancellationToken);
    }
}
