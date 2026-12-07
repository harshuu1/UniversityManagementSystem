using Application.Modules.FileIntegration.Queries;
using Entities.Enums;
using MediatR;
using Services;

namespace Application.Modules.FileIntegration.Handler;

public class GetFileColumnsHandler(IFileColumnReaderService _fileColumnReaderService) : IRequestHandler<GetFileColumnsQuery, (bool IsSuccess, object Result)>
{
    public async Task<(bool IsSuccess, object Result)> Handle(
        GetFileColumnsQuery query,
        CancellationToken cancellationToken)
    {
        var request = query.Request;

        var extString = Path.GetExtension(request.FileName)?
                            .ToLower()
                            .Replace(".", "");

        if (string.IsNullOrWhiteSpace(extString))
            return (false, "Invalid or missing file extension.");

        bool isParsed = Enum.TryParse<FileExtention>(extString, true, out var fileExt);

        if (!isParsed)
            return (false, "Invalid or unsupported file type.");

        if (request.IntegrationName == IntegrationName.XMLIntegration)
        {
            if (fileExt != FileExtention.xml)
                return (false, "Only XML file is allowed for XML integration.");
        }
        else
        {
            if (fileExt != FileExtention.csv && fileExt != FileExtention.xlsx)
                return (false, "Only CSV or XLSX files are allowed nm .");
        }

        return await _fileColumnReaderService.GetFileColumnsAsync(request);
    }
}