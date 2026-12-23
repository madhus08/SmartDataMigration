using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataSource
    {
        IAsyncEnumerable<MigrationRecord> GetAllRecordFromSource();
        MigrationRecord GetRecordById(string recordId);

    }
}
