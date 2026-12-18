namespace SmartDataMigration.Models
{
    public class MigrationRecord
    {
        public string RecordId { get; set; }
        public Dictionary<string, object> Fields { get; set; }
        public string EntityName { get; set; }
    }
}
