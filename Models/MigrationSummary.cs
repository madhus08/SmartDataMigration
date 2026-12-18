using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDataMigration.Models
{
    public class MigrationSummary
    {
        public bool IsMigrationSuccessful { get; set; }
        public int TotalRecordsProcessed { get; set; }
        public int TotalRecordsSuccessfullyMigrated { get; set; }
        public int? TotalRecordsFailed { get; set; }
        public int? TotalRecordsSkipped { get; set; }
    }
}
