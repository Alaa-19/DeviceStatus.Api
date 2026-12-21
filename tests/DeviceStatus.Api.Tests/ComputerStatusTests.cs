namespace DeviceStatus.Api.Tests;

[TestClass]
public sealed class ComputerStatusTests
{
    [TestMethod]
    public void OfflineStatus_StoredValue_Is1()
    {
        // Arrange
        int actual;
        int expected = 1;
        
        // Act
        actual = (int)ComputerStatus.Offline;

        // Assert
        Assert.AreEqual(expected, actual, "Offline is stored as 1 in the database; changing it corrupts existing rows.");
    }
} 