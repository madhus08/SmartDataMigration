using SmartDataMigration.Configuration;
using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataTransformer //Transforms record values and fields
    {
        MigrationRecord Transform(MigrationRecord sourceRecord, EntityMapping entityMapping, EntitySchema destinationSchema); //transforms a source record into a destination record based on the entity mapping and destination schema
    }
}
