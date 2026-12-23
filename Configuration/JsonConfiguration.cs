namespace SmartDataMigration.Configuration
{
    public class JsonConfiguration //where the JSON file is and how to read it
    {
        public string FilePath { get; set; }
        public string? RootElement { get; set; }
        public string Encoding { get; set; } = "UTF-8";
    }
}
