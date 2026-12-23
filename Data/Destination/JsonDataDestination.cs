using SmartDataMigration.Interfaces;
using SmartDataMigration.Models;

namespace SmartDataMigration.Data.Destination
{
    public class JsonDataDestination : IDataDestination
    {
        public Task CreateNewRecordAsync(MigrationRecord newRecord)
        {
            throw new NotImplementedException();
        }

        public Task<EntitySchema> GetEntitySchemaAsync(string entityName)
        {
            throw new NotImplementedException();
        }

        public Task UpdateRecordAsync(MigrationRecord updatedRecord, string recordId)
        {
            throw new NotImplementedException();
        }
    }
}
