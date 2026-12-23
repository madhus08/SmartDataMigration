using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataDestination
    {
        async Task CreateNewRecord(MigrationRecord newRecord);
        async Task UpdateRecord(MigrationRecord updatedRecord, string recordId);
    }
}
