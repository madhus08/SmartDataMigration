using SmartDataMigration.Models;

namespace SmartDataMigration.Interfaces
{
    public interface IDataValidator //Validates records before migration
    {
        List<string> Validate(MigrationRecord record, EntitySchema destinationSchema); //returns a list of validation errors
    }
}
