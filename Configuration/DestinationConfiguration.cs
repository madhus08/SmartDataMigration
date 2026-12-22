namespace SmartDataMigration.Configuration
{
    public class DestinationConfiguration
    {
        public JsonConfiguration? JsonFile { get; set; }
        public Type DestinationType { get; set; }
       
    }
    public enum Type
    {
        JSON,
        SQL,
        RESTAPI
    }
}
