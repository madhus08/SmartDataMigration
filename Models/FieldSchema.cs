namespace SmartDataMigration.Models
{
    public class FieldSchema
    {
        public string FieldName { get; set; }
        public Type DataType { get; set; }
        public bool IsNullable { get; set; }
    }
}
