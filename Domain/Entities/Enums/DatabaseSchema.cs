using System;

namespace Entities.Enums
{
    public enum DatabaseSchema
    {
        Config,
        Admin,
        App,
        config = Config,
        admin = Admin,
        app = App
    }

    public static class SchemaTypeExtensions
    {
        public static string ToSchemaName(this DatabaseSchema schemaType)
        {
            return schemaType switch
            {
                DatabaseSchema.Config => "config",
                DatabaseSchema.Admin => "admin",
                DatabaseSchema.App => "app",
                _ => throw new ArgumentOutOfRangeException(nameof(schemaType), schemaType, null)
            };
        }
    }
}
