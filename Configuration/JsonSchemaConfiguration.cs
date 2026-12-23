namespace SmartDataMigration.Configuration
{
    public class JsonSchemaConfiguration //the structure of the destination data
    {
        public string FilePath { get; set; }
        public string? RootElement { get; set; }
    }
}
