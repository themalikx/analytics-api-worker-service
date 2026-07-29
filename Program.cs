using ApiTrackingWorker;
using MassTransit;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((context, services) =>
{
    services.AddSingleton<IClickHouseInserter, ClickHouseInserter>();
    services.AddMassTransit(x =>
    {
        x.AddConsumer<ApiHitBatchConsumer>();

        x.UsingRabbitMq((mtContext, cfg) =>
        {
            var rabbitConfig = context.Configuration.GetSection("RabbitMq");

            cfg.Host(rabbitConfig["Host"], rabbitConfig["VirtualHost"], h =>
            {
                h.Username(rabbitConfig["Username"] ?? "");
                h.Password(rabbitConfig["Password"] ?? "");
            });

            cfg.ReceiveEndpoint("api-hits-clickhouse-queue", e =>
            {
                // The publisher (curl / management API) sends plain JSON with no
                // MassTransit envelope, so tell MassTransit to deserialize the
                // body directly into ApiHitEvent instead of expecting its own format.
                e.UseRawJsonSerializer(RawSerializerOptions.AddTransportHeaders);

                // Bind our queue to the exchange/routing key already used by the
                // producer. Change ExchangeType below if api_tracking_exchange
                // was declared as something other than "topic".
                e.Bind("api_tracking_exchange", s =>
                {
                    s.ExchangeType = "topic";
                    s.RoutingKey = "api.hits";
                });

                e.PrefetchCount = 1000;

                e.Batch<ApiHitEvent>(b =>
                {
                    b.MessageLimit = 500;
                    b.TimeLimit = TimeSpan.FromSeconds(5);
                    b.Consumer<ApiHitBatchConsumer, ApiHitEvent>(mtContext);
                });
            });
        });
    });
});

IHost host = builder.Build();
host.Run();
