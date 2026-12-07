using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public sealed class DownloadJsonFileRestPullIntegrationHandler: IRequestHandler<DownloadJsonTemplateQuery, FileResult>
    {
        private readonly IRestPullIntegration _repository;

        public DownloadJsonFileRestPullIntegrationHandler(IRestPullIntegration repository)
        {
            _repository = repository;
        }

        public async Task<FileResult> Handle(DownloadJsonTemplateQuery request,CancellationToken cancellationToken)
        {
           
            var (jsonContent, fileName) = await _repository.GetJsonTemplateByIntegrationId(request.IntegrationId,request.IsPush);

            if (string.IsNullOrWhiteSpace(jsonContent))
                throw new FileNotFoundException("JSON template not found");

            //  Default filename based on Push / Pull
            if (string.IsNullOrWhiteSpace(fileName))
            {
                fileName = request.IsPush
                    ? "request-template.json"
                    : "response-template.json";
            }

            return new FileContentResult(
                Encoding.UTF8.GetBytes(jsonContent),
                "application/json"
            )
            {
                FileDownloadName = fileName
            };
        }
    }
}
