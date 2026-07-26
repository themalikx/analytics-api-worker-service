using System.Text.Json.Serialization;

namespace ApiTrackingWorker;

/// <summary>
/// Mirrors the JSON payload published onto the "api_tracking_exchange" exchange
/// with routing key "api.hits". Field names use JsonPropertyName because the
/// producer sends snake_case, not the default camelCase/PascalCase.
/// </summary>
public sealed class ApiHitEvent
{
    [JsonPropertyName("store_id")]
    public uint StoreId { get; set; }

    [JsonPropertyName("customer_id")]
    public uint CustomerId { get; set; }

    [JsonPropertyName("customer_email")]
    public string CustomerEmail { get; set; } = "";

    [JsonPropertyName("customer_role")]
    public string CustomerRole { get; set; } = "";

    [JsonPropertyName("is_guest")]
    public bool IsGuest { get; set; } = true;

    [JsonPropertyName("session_id")]
    public string SessionId { get; set; } = "";

    [JsonPropertyName("http_method")]
    public string HttpMethod { get; set; } = "";

    [JsonPropertyName("endpoint")]
    public string Endpoint { get; set; } = "";

    [JsonPropertyName("controller")]
    public string Controller { get; set; } = "";

    [JsonPropertyName("action_name")]
    public string ActionName { get; set; } = "";

    [JsonPropertyName("query_string")]
    public string QueryString { get; set; } = "";

    [JsonPropertyName("status_code")]
    public ushort StatusCode { get; set; }

    [JsonPropertyName("response_time_ms")]
    public uint ResponseTimeMs { get; set; }

    [JsonPropertyName("request_bytes")]
    public uint RequestBytes { get; set; }

    [JsonPropertyName("response_bytes")]
    public uint ResponseBytes { get; set; }

    [JsonPropertyName("api_key_id")]
    public string ApiKeyId { get; set; } = "";

    [JsonPropertyName("client_app")]
    public string ClientApp { get; set; } = "";

    [JsonPropertyName("error_message")]
    public string ErrorMessage { get; set; } = "";

    [JsonPropertyName("ip_address")]
    public string IpAddress { get; set; } = "";

    [JsonPropertyName("user_agent")]
    public string UserAgent { get; set; } = "";

    [JsonPropertyName("referer")]
    public string Referer { get; set; } = "";

    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; } = "";

    [JsonPropertyName("country_name")]
    public string CountryName { get; set; } = "";

    [JsonPropertyName("region")]
    public string Region { get; set; } = "";

    [JsonPropertyName("city")]
    public string City { get; set; } = "";

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}
