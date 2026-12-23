using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataDestination
    {
        int CreateNewRecord(MigrationRecord newRecord);
        bool UpdateRecord(MigrationRecord updatedRecord, string recordId);
    }
}
