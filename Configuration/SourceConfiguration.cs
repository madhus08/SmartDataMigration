namespace SmartDataMigration.Configuration
{
    public class SourceConfiguration
    {
        public JsonConfiguration? JsonFile { get; set; }
        public ConnectorType SourceType { get; set; }
    }
}
