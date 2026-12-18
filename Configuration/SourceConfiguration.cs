namespace SmartDataMigration.Configuration
{
    public class SourceConfiguration
    {
        public JsonConfiguration? JsonSourceConfiguration { get; set; }
        public string SourceType { get; set; }
        public string? ConnectionString { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
