namespace ClearBank.DeveloperTest.Types;

public class DataStoreOptions
{
    public static string DataStoreOptionsName = "DataStore";
    
    public DataStoreType Type { get; set; }
}

public enum DataStoreType
{
    Primary,
    Backup
}