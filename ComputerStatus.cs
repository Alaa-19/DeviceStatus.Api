using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ComputerStatus
{
    Unknown = 0,
    Offline = 1,
    Online = 2,
    InRepair = 3,
    Removed = 4
}