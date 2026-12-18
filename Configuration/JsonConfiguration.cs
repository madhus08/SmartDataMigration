namespace SmartDataMigration.Configuration
{
    public class JsonConfiguration
    {
        public string FilePath { get; set; }
        public string? RootElement { get; set; }
        public string Encoding { get; set; } = "UTF-8";
    }
}
