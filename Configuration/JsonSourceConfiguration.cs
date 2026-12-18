using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDataMigration.Configuration
{
    public class JsonSourceConfiguration
    {
        public string FilePath { get; set; }
        public string? RootElement { get; set; }
        public string Encoding { get; set; } = "UTF-8";
    }
}
