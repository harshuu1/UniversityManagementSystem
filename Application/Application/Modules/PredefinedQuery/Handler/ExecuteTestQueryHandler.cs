using Dapper;
using Entities.Models.Auth;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class ExecuteTestQueryHandler(IPredefinedQueryRepository repository, UserInfo userInfo): IRequestHandler<ExecuteTestQuery, IActionResult>
    {
        private readonly IPredefinedQueryRepository _repository = repository;
        private readonly IUserInfo _userInfo = userInfo;

        public async Task<IActionResult> Handle(ExecuteTestQuery request, CancellationToken cancellationToken)
        {
            var query = await _repository.GetById(request.Id);
            if (query == null)
                return new NotFoundResult();

            var sql = query.DynamicQuery?.Trim() ?? string.Empty;

            var dynamicParameters = new DynamicParameters();

            // Replace @UserId, @RoleId
            if (sql.Contains("@UserId") || sql.Contains("@RoleId"))
            {
                sql = sql.Replace("@UserId", _userInfo.UserId.ToString());
                sql = sql.Replace("@RoleId", _userInfo.RoleId.ToString());
            }

            // Add dynamic parameters
            if (request.Request.Parameters != null)
            {
                foreach (var param in request.Request.Parameters)
                {
                    if (param.Key.Equals("roleid", StringComparison.OrdinalIgnoreCase))
                    {
                        dynamicParameters.Add($"@{param.Key}", _userInfo.RoleId);
                    }
                    else if (param.Key.Equals("userid", StringComparison.OrdinalIgnoreCase))
                    {
                        dynamicParameters.Add($"@{param.Key}", _userInfo.UserId);
                    }
                    else
                    {
                        dynamicParameters.Add($"@{param.Key}", param.Value);
                    }
                }
            }

            // Remove ending semicolon
            sql = Regex.Replace(sql, @";\s*$", string.Empty);

            // Add default order by if not exist
            if (!Regex.IsMatch(sql, @"\border\s+by\b", RegexOptions.IgnoreCase))
                sql += " ORDER BY (SELECT NULL)";

            // Page settings
            var pageSize = Math.Min(request.Request.PageSize, 50);
            var pageNumber = request.Request.PageOffset > 0 ? request.Request.PageOffset : 1;

            dynamicParameters.Add("@PageNumber", pageNumber);
            dynamicParameters.Add("@PageSize", pageSize);

            // Detect aggregate queries for CHARTS
            bool isAggregateQuery =
                Regex.IsMatch(sql, @"\bCOUNT\s*\(|\bSUM\s*\(|\bAVG\s*\(|\bMIN\s*\(|\bMAX\s*\(", RegexOptions.IgnoreCase)
                || Regex.IsMatch(sql, @"\bGROUP\s+BY\b", RegexOptions.IgnoreCase);

            string finalSql = sql;

            // Skip paging for chart queries
            if (!isAggregateQuery)
            {
                finalSql = $@"
                    {sql}
                    OFFSET (@PageNumber - 1) * @PageSize ROWS
                    FETCH NEXT @PageSize ROWS ONLY;
                ";
            }

            // Execute SQL
            var dynamicResult = await _repository.ExecuteQuery(finalSql, dynamicParameters);

            var result = dynamicResult
                .Select(row => (IDictionary<string, object>)row)
                .ToList();

          
            return new OkObjectResult(new
            {
                success = true,
                isAggregate = isAggregateQuery,  

                totalRecords = isAggregateQuery
                ? result.FirstOrDefault()?.Values.FirstOrDefault() ?? 0
                 : result.Count,

                data = result
            });
        }
    }
}
