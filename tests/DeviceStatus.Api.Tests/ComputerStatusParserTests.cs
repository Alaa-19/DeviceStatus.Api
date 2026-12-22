namespace DeviceStatus.Api.Tests;

[TestClass]
public sealed class ComputerStatusParserTests
{
    [TestMethod]
    [DataRow("Offline", ComputerStatus.Offline)]
    [DataRow("online", ComputerStatus.Online)]
    [DataRow("Removed", ComputerStatus.Removed)]
    [DataRow("UnKNoWn", ComputerStatus.Unknown)]
    [DataRow("inRepair", ComputerStatus.InRepair)]
    [DataRow("ONLINE", ComputerStatus.Online)]
    public void ParseOrNull_ValidStatus_ReturnsMatchingStatus(string input, ComputerStatus expectedStatus)
    {
        // Arrange

        // Act
        var actual = ComputerStatusParser.ParseOrNull(input);
        // Assert
        Assert.AreEqual(expectedStatus, actual);
    }
    [TestMethod]
    [DataRow("aaaa")]
    [DataRow("")]
    [DataRow("1", DisplayName ="Invalid status input 1")]
    [DataRow("99", DisplayName ="Invalid status input 99")]
    [DataRow(" unknown")]
    [DataRow("In Repair")]
    [DataRow("unkown")]
    public void ParseOrNull_InvalidStatus_ReturnsNull(string input)
    {
        // Arrange
        
        // Act
        var actual = ComputerStatusParser.ParseOrNull(input);
        // Assert
        Assert.IsNull(actual);
    }
}