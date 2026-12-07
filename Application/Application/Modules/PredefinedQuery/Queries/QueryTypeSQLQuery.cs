using Entities.Enums;

namespace Application.Modules.PredefinedQuery.Queries
{
    public static class QueryTypeSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        public static  string GetAll = $@"
            SELECT Id, Name
            FROM [{AdminSchema}].QueryType
            ORDER BY Name";
    }
}
