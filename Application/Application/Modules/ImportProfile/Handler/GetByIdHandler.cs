using DTOs.ImportProfile;
using Interfaces;
using MediatR;

using static Application.Modules.ImportProfile.Queries.ImportProfileQueries;

namespace Application.Modules.ImportProfile.Handler
{
    public class GetByIdHandler(IImportProfile repository) : IRequestHandler<GetByIdQuery, ImportProfileDTO?>
    {
        private readonly IImportProfile _repository = repository;

        public async Task<ImportProfileDTO?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetById(request.id);
            return result;
        }
    }
}
