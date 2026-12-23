using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataDestination
    {
        Task CreateNewRecord(MigrationRecord newRecord);
        Task UpdateRecord(MigrationRecord updatedRecord, string recordId);
    }
}
