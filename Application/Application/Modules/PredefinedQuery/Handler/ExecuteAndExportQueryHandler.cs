using Dapper;
using MediatR;
using System.Data;
using ClosedXML.Excel;
using System.Text.RegularExpressions;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;
using Interfaces;

public class ExecuteAndExportQueryHandler(IPredefinedQueryRepository repository) : IRequestHandler<GetExecuteAndExportQuery, (byte[] FileBytes, string FileName)>
{
    private readonly IPredefinedQueryRepository _repository = repository;

    public async Task<(byte[] FileBytes, string FileName)> Handle(
        GetExecuteAndExportQuery request, CancellationToken cancellationToken)
    {
        var predefined = await _repository.GetById(request.Exid);
        if (predefined == null)
            throw new KeyNotFoundException($"Predefined query with ID {request.Exid} not found.");

        //  Remove whitespace + trailing semicolon
        var sql = predefined.DynamicQuery?.Trim().TrimEnd(';') ?? string.Empty;

        var parameters = new DynamicParameters();

        if (request.Parameters != null)
        {
            foreach (var p in request.Parameters)
            {
                if (p.Key.Equals("Exid", StringComparison.OrdinalIgnoreCase) ||
                    p.Key.Equals("pageoffset", StringComparison.OrdinalIgnoreCase) ||
                    p.Key.Equals("pagesize", StringComparison.OrdinalIgnoreCase))
                    continue;

                parameters.Add($"@{p.Key}", p.Value);
            }
        }

        if (!Regex.IsMatch(sql, @"^\s*SELECT\b", RegexOptions.IgnoreCase))
            throw new InvalidOperationException("Pagination can only be applied to SELECT statements.");

        if (!Regex.IsMatch(sql, @"\border\s+by\b", RegexOptions.IgnoreCase))
            sql += " ORDER BY (SELECT NULL)";

        var startRow = Math.Max(request.PageOffset, 1);
        var rowsToFetch = Math.Max(request.PageSize - request.PageOffset + 1, 10);
        var pagedSql = $"{sql} OFFSET {startRow - 1} ROWS FETCH NEXT {rowsToFetch} ROWS ONLY";

        var dynamicResult = await _repository.ExecuteQuery(pagedSql, parameters);
        var result = dynamicResult.Select(r => (IDictionary<string, object>)r).ToList();

        if (!result.Any())
            throw new InvalidOperationException("No data found for the selected page and parameters.");

        var dt = ConvertToDataTable(result);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(dt, "Result");
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var safeName = string.IsNullOrWhiteSpace(predefined.Name)
            ? "QueryResult"
            : Regex.Replace(predefined.Name, @"[^\w\-]", "_");
        var fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        return (stream.ToArray(), fileName);
    }

    private DataTable ConvertToDataTable(List<IDictionary<string, object>> rows)
    {
        var dt = new DataTable();
        if (!rows.Any())
            return dt;

        foreach (var key in rows[0].Keys)
            dt.Columns.Add(key);

        foreach (var row in rows)
        {
            var dr = dt.NewRow();
            foreach (var key in row.Keys)
                dr[key] = row[key] ?? DBNull.Value;
            dt.Rows.Add(dr);
        }

        return dt;
    }
}