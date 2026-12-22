public static class ComputerStatusParser
{
    public static ComputerStatus? ParseOrNull(string status)
    {
        var statuses = Enum.GetNames<ComputerStatus>();
        if (!statuses.Contains(status, StringComparer.OrdinalIgnoreCase))
        {
            return null;
        }
        return Enum.Parse<ComputerStatus>(status, ignoreCase: true);    
    }
}