namespace SmartDataMigration.Configuration
{
    public class EntitySchemaDefinition
    {
        public string EntityName { get; set; }
        public List<FieldSchemaDefinition> Fields { get; set; } = new List<FieldSchemaDefinition>();
    }
}
