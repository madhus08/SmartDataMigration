namespace SmartDataMigration.Configuration
{
    public class SourceConfiguration
    {
        public JsonConfiguration? JsonFile { get; set; }
        public Type SourceType { get; set; }
    }
}
