using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.ImportProfile.Queries.ImportProfileQueries;

namespace Application.Modules.ImportProfile.Handler
{
    public class GetImporterHandler(IImportProfile repository) : IRequestHandler<GetImporterQuery, Response>
    {
        private readonly IImportProfile _repository = repository;

        public async Task<Response> Handle(GetImporterQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetImporter(request.Request, request.id);
            return result;
        }
    }
}
