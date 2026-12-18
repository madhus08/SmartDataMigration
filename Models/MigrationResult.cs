namespace SmartDataMigration.Models
{
    public class MigrationResult
    {
        public bool IsSuccess { get; set; }
        public string RecordId { get; set; }
        public string EntityName { get; set; }
        public MigrationError? MigrationError { get; set; }
    }
    public class MigrationError
    {
        public string ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
        public DateTimeOffset ErrorDateTime { get; set; }
    }
}
