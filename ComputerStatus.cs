using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ComputerStatus
{
    Unknown,
    Offline,
    Online,
    InRepair,
    Removed
}