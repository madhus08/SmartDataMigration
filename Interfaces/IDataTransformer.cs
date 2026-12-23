using SmartDataMigration.Configuration;
using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataTransformer
    {
        MigrationRecord Transform(MigrationRecord sourceRecord, EntityMapping entityMapping, EntitySchema destinationSchema);
    }
}
