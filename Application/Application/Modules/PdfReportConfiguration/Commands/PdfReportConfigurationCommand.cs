using DTOs.PdfReportConfiguration;
using MediatR;

namespace Application.Modules.PdfReportConfiguration.Commands
{
    public static class PdfReportConfigurationCommands
    {
        // Create PdfReportConfiguration
        public sealed record CreatePdfReportConfigurationCommand(PRCDto Dto) : IRequest<int>;

        // Update PdfReportConfiguration
        public sealed record UpdatePdfReportConfigurationCommand(PRCDto Dto) : IRequest<bool>;

        // Delete PdfReportConfiguration
        public sealed record DeletePdfReportConfigurationCommand(int Id) : IRequest<bool>;
        
        // Save PdfFieldMappingCommand
        public record SavePdfFieldMappingCommand(PRCMappingDto Dto) : IRequest<int>;
        
        //Delete PdfFieldMappingCommand
        public record DeletePdfFieldMappingCommand(int Id) : IRequest<bool>;
        
        //Save PdfReportControlMappingCommand
        public sealed record SavePdfReportControlMappingCommand(PRCDto Dto) : IRequest<bool>;
       
        //Delete PdfReportControlMappingCommand
        public sealed record DeletePdfReportControlMappingCommand(int Id) : IRequest<bool>;
    }
}
