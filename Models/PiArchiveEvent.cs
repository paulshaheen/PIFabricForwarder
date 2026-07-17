using System.Text.Json.Serialization;

namespace PIFabricForwarder.Models;

/// <summary>
/// Canonical event shape that the forwarder publishes to Fabric Eventstream.
/// Field names are deliberately short to keep AMQP payloads small at fleet scale.
/// </summary>
public sealed class PiArchiveEvent
{
    [JsonPropertyName("webId")]    public string WebId { get; set; } = "";
    [JsonPropertyName("tag")]      public string Tag { get; set; } = "";
    [JsonPropertyName("ts")]       public DateTimeOffset Ts { get; set; }
    [JsonPropertyName("value")]    public object? Value { get; set; }
    [JsonPropertyName("valueType")] public string? ValueType { get; set; }
    [JsonPropertyName("questionable")] public bool Questionable { get; set; }
    [JsonPropertyName("substituted")]  public bool Substituted { get; set; }
    [JsonPropertyName("plant")]    public string Plant { get; set; } = "";
    [JsonPropertyName("source")]   public string Source { get; set; } = "channel";
    [JsonPropertyName("host")]     public string Host { get; set; } = Environment.MachineName;
}
