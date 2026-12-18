namespace SmartDataMigration.Configuration
{
    public class MigrationConfiguration
    {
        public SourceConfiguration Source { get; set; }
        public DestinationConfiguration Destination { get; set; }
        public List<EntityMapping> Entities { get; set; } = new();
    }
}
