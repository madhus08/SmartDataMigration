using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDataMigration.Configuration
{
    public class DestinationConfiguration
    {
        public JsonSourceConfiguration? JsonDestinationConfiguration { get; set; }
        public string DestinationType { get; set; }
        public string? ConnectionString { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
