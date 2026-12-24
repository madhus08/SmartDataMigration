using SmartDataMigration.Configuration;
using SmartDataMigration.Models;
using System.Text.Json;

namespace SmartDataMigration.Services
{
    public class JsonSchemaLoader
    {
        public async Task<List<EntitySchema>> LoadAsync(JsonSchemaConfiguration configuration)
        {
            List<EntitySchema> entitySchemas = new();
            using FileStream stream = File.OpenRead(configuration.FilePath);
            using JsonDocument doc = await JsonDocument.ParseAsync(stream);
            JsonElement rootElement = doc.RootElement;
            if(rootElement.ValueKind != JsonValueKind.Object)
            {
                var deserialize = JsonSerializer.Deserialize<List<EntitySchema>>(rootElement.GetRawText());
                if (deserialize is not null)
                {
                    entitySchemas.AddRange(deserialize);
                }
            }
            else
            {
                var deserialize = JsonSerializer.Deserialize<EntitySchema>(rootElement.GetRawText());
                if (deserialize is not null)
                {
                    entitySchemas.Add(deserialize);
                }
            }
            return entitySchemas;

            //throw new NotImplementedException();
        }
        private Type ResolveDataType(string dataType)
        {
            if (dataType.GetType() == typeof(string))
            {
                return typeof(string);
            }
            else if (dataType.GetType() == typeof(int))
            {
                return typeof(int);
            }
            else if (dataType.GetType() == typeof(long))
            {
                return typeof(long);
            }
            else if (dataType.GetType() == typeof(decimal))
            {
                return typeof(decimal);
            }
            else if (dataType.GetType() == typeof(double))
            {
                return typeof(double);
            }
            else if (dataType.GetType() == typeof(bool))
            {
                return typeof(bool);
            }
            else if (dataType.GetType() == typeof(DateTime))
            {
                return typeof(DateTime);
            }
            else if(dataType.GetType() == typeof(Guid))
            {
                return typeof(Guid);
            }
            else
            {
                throw new NotImplementedException($"Data type {dataType} is not supported.");
            }
        }
    }
}
