namespace SmartDataMigration.Configuration
{
    public class JsonConfiguration
    {
        public string SourceFilePath { get; set; }
        public string DestinationFilePath { get; set; }
        public string? RootElement { get; set; }
        public string Encoding { get; set; } = "UTF-8";
    }
}
