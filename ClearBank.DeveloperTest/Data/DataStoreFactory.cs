using System;
using System.Collections.Generic;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Data;

public interface IDataStoreFactory
{
    public IDataStore Create(DataStoreType dataStoreType);
}

public class DataStoreFactory : IDataStoreFactory
{
    private readonly Dictionary<DataStoreType, IDataStore> _dataStores = new()
    {
        { DataStoreType.Primary, new AccountDataStore() },
        { DataStoreType.Backup, new BackupAccountDataStore() }
    };
    
    public IDataStore Create(DataStoreType dataStoreType)
    {
        if (_dataStores.TryGetValue(dataStoreType, out var dataStore))
            return dataStore;
        
        throw new ArgumentException($"Unknown data store type: {dataStoreType}");
    }
}