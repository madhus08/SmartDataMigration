using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDataMigration.Models
{
    public class MigrationError
    {
        public string RecordId { get; set; }
        public string ErrorMessage { get; set; }
        public string StackTrace { get; set; }
    }
}
