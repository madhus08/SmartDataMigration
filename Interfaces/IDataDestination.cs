using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataDestination //Writes records to the destination
    {
        Task<EntitySchema> GetEntitySchemaAsync(string entityName); //retrieves the destination entity's schema
        Task CreateNewRecord(MigrationRecord newRecord); //creates a destination record
        Task UpdateRecord(MigrationRecord updatedRecord, string recordId); //updates an existing destination record
    }
}
