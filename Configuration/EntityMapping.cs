using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDataMigration.Configuration
{
    public class EntityMapping
    {
        public string SourceEntityName { get; set; }
        public string DestinationEntityName { get; set; }
        public List<FieldMapping> Fields { get; set; } = new();
    }
}
