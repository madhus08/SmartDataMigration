using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataSource //Reads records from the source
    {
        IAsyncEnumerable<MigrationRecord> GetAllRecordFromSource(); //retrieves all records from the source
        MigrationRecord GetRecordById(string recordId); //retrieves a specific record by its ID

    }
}
