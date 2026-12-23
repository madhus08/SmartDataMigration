using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataSource
    {
        IEnumerable<MigrationRecord> GetAllRecordFromSource();
        MigrationRecord GetRecordById(string recordId);

    }
}
