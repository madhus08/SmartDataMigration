using SmartDataMigration.Configuration;
using SmartDataMigration.Models;
using System.Text.Json;

namespace SmartDataMigration.Services
{
    public class JsonSchemaLoader
    {
        public async Task<List<EntitySchema>> LoadAsync(JsonSchemaConfiguration configuration)
        {
            if (string.IsNullOrWhiteSpace(configuration.FilePath))
            {
                throw new ArgumentException("File path cannot be null or empty.", nameof(configuration.FilePath));
            }
            using FileStream file = File.OpenRead(configuration.FilePath);
            using JsonDocument document = await JsonDocument.ParseAsync(file);
            JsonElement rootElement = document.RootElement;

            // If RootElement is configured, locate the entity array inside it.
            if (!string.IsNullOrWhiteSpace(configuration.RootElement))
            {
                if (rootElement.ValueKind != JsonValueKind.Object ||
                    !rootElement.TryGetProperty(configuration.RootElement, out JsonElement nestedElement))
                {
                    throw new InvalidDataException(
                        $"Root element '{configuration.RootElement}' was not found in the schema file.");
                }

                rootElement = nestedElement;
            }
            if (rootElement.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidDataException(
            "The schema must contain an array of entity definitions.");
            }
            // Deserialize into configuration models first.
            List<EntitySchemaDefinition> definitions = JsonSerializer.Deserialize<List<EntitySchemaDefinition>>(rootElement.GetRawText())
        ?? throw new InvalidDataException("Could not deserialize entity definitions.");

            // Convert configuration models into runtime models.
            List<EntitySchema> entitySchemas = definitions.Select(entity => new EntitySchema
            {
                EntityName = entity.EntityName,
                Fields = entity.Fields.Select(field => new FieldSchema
                {
                    FieldName = field.FieldName,
                    DataType = ResolveDataType(field.DataType),
                    IsNullable = field.IsNullable
                }).ToList()
            }).ToList();
            return entitySchemas;
        }
        private Type ResolveDataType(string dataType)
        {
            dataType = dataType.Trim().ToLowerInvariant();
            switch (dataType)
            {
                case "string":
                    return typeof(string);
                case "int":
                    return typeof(int);
                case "long":
                    return typeof(long);
                case "decimal":
                    return typeof(decimal);
                case "double":
                    return typeof(double);
                case "bool":
                    return typeof(bool);
                case "datetime":
                    return typeof(DateTime);
                case "guid":
                    return typeof(Guid);
                default:
                    throw new NotSupportedException($"Data type '{dataType}' is not supported.");
            }
        }

    }
}
