namespace SmartDataMigration.Configuration
{
    public class DestinationConfiguration
    {
        public JsonConfiguration? JsonFile { get; set; }
        public ConnectorType DestinationType { get; set; }
        public JsonSchemaConfiguration? JsonSchema { get; set; }

    }
    public enum ConnectorType
    {
        Unknown,
        JSON,
        SQL,
        RESTAPI
    }
}
