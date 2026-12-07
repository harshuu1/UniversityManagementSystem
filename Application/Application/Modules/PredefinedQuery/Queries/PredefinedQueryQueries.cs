using DTOs.PredefindQuery;
using Entities.Models.FieldDefination;
using Entities.Models.PredefinedQuery;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace Application.Modules.PredefinedQuery.Queries
{
    public class PredefinedQueryQueries
    {
        public sealed record GetAllPredefinedQuery(Request Request) : IRequest<Response>;

        public sealed record GetPredefinedQueryChildrenPagedQuery(int ParentId ) : IRequest<Response>;
        public sealed record GetAllPredefinedQueries(int? QueryTypeId) : IRequest<IEnumerable<PredefinedQueryModel>>;
        public sealed record GetPredefinedQueryById(int Id) : IRequest<PredefinedQueryDto>;
        public record GetAllQueryTypesQuery(bool IncludeDefaultOnly = false) : IRequest<IEnumerable<QueryTypeModel>>;
        public sealed record GetFieldTypesQuery() : IRequest<IEnumerable<FieldTypeModel>>;
        public sealed record GetPredefinedQueriesForDropdownQuery() : IRequest<IEnumerable<PredefinedQueryModel>>;
        public sealed record GetExecuteAndExportQuery(int Exid, int PageOffset = 1, int PageSize = 10, Dictionary<string, string>? Parameters = null) : IRequest<(byte[] FileBytes, string FileName)>;
        public sealed record ExecuteTestQuery(int Id, QueryExecutionRequestModel Request) : IRequest<IActionResult>;
        public sealed record GetPdfReportConfigurationUsageQuery(int Id) : IRequest<PredefinedQueryUsageDtoModel>;
        public sealed record GetReportingDetailQueryQuery(int CurrentQueryId) : IRequest<List<DetailQueryDto>>;


    }
}