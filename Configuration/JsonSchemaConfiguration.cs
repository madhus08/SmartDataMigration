namespace SmartDataMigration.Configuration
{
    public class JsonSchemaConfiguration //tells us where to find the schema file
    {
        public string FilePath { get; set; }
        public string? RootElement { get; set; }
    }
}
