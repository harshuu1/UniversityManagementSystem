using DTOs.PdfReportConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PdfReportConfiguration.Queries
{
    public class PdfReportConfigurationQuerie
    {
        // MAIN CRUD
        public sealed record GetPdfReportConfigurationByIdQuery(int Id) : IRequest<PRCDto>;

        public sealed record GetPdfReportConfigurationQuery(Request Request): IRequest<Response>;

        // CONTROL MAPPING
        public sealed record GetPdfReportControlMappingsQuery(int ReportId) : IRequest<IEnumerable<PRCMappingDto>>;

        // FIELD MAPPING
        public record GetPdfFieldsQuery(int ReportId) : IRequest<IEnumerable<PdfFieldDto>>;
       
        //FieldMappingsByTabQuery
        public record GetFieldMappingsByTabQuery( int ReportId, int TabIndex, int? DetailEntityId, int? DetailQueryId) : IRequest<IEnumerable<PRCMappingDto>>;
        
        //tPdfTableFieldsQuery
        public record GetPdfTableFieldsQuery(int TableId): IRequest<IEnumerable<PdfFieldDto>>;
        
        //FieldMappingsPagedQuery
        public record GetFieldMappingsPagedQuery(FieldMappingRequest Request): IRequest<Response>;

        //Get All

        public sealed record GetPdfReportAllQuery() : IRequest<List<PdfReportDto>>;



    }
}