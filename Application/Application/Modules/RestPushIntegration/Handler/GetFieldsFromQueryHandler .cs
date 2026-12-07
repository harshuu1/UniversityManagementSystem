using System.Data;
using System.Text.RegularExpressions;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetFieldsFromQueryHandler(IRestPushIntegration _repository) : IRequestHandler<GetFieldsFromQuery, IActionResult>
    {
        public async Task<IActionResult> Handle(GetFieldsFromQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var query = await _repository.CheckDynamicQuery(request.QueryId);
                if (string.IsNullOrWhiteSpace(query))throw new KeyNotFoundException("Query not found for the given ID.");

                if (request.IsEmailTemplate)
                {
                    var paramNames = Regex.Matches(query, @"@\w+")
                                          .Cast<Match>()
                                          .Select(m => m.Value)
                                          .Distinct();

                    foreach (var param in paramNames)
                        query = Regex.Replace(query, param + @"\b", "NULL");
                }
                var schemaTable = await _repository.GetFieldsFromQuery(query);
                if (schemaTable == null || schemaTable.Rows.Count == 0)
                    throw new KeyNotFoundException("No fields found in the query result.");

                var fieldTypeMap = await _repository.GetFieldTypeMapByQuery(request.QueryId);
                var restrictedTypeIds = new HashSet<int> { 21, 22, 25, 27, 28 };
                var result = schemaTable.Rows
                    .Cast<DataRow>()
                    .Select(row =>
                    {
                        var columnName = row["ColumnName"]?.ToString() ?? "";
                        var lowerName = columnName.ToLower();
                        return new
                        {
                            FieldName = columnName,
                            DataType = row["DataTypeName"]?.ToString()?.ToLower(),
                            TypeId = fieldTypeMap.TryGetValue(lowerName, out var typeId)
                                        ? typeId
                                        : 0
                        };
                    })
                    .Where(x => !request.IsEmailTemplate
                                || !restrictedTypeIds.Contains(x.TypeId))
                    .Select(x => new
                    {
                        fieldName = x.FieldName,
                        dataType = x.DataType
                    })
                    .Distinct()
                    .ToList();

                if (result.Any())
                {
                    return new OkObjectResult(result);
                }
                else
                {
                    throw new KeyNotFoundException($"No fields found for QueryId {request.QueryId}");
                }
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new
                {
                    message = "Failed to fetch fields from query.",
                    error = ex.Message
                });
            }
        }
    }
}