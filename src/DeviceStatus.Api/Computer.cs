public class Computer
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public ComputerStatus Status { get; set; }
    public required string MacAddress { get; init; }
    public required string Manufacturer { get; init; }
    public required string Model { get; init; }
    public DateTime LastSeen { get; set; }
}