using DTOs.ImportProfile;
using Interfaces;
using MediatR;

using static Application.Modules.ImportProfile.Queries.ImportProfileQueries;

namespace Application.Modules.ImportProfile.Handler
{
    public class GetByTableIdHandler(IImportProfile repository) : IRequestHandler<GetsByTableIdQuery, IEnumerable<ImportProfileDTO>>
    {
        private readonly IImportProfile _repository = repository;

        public async Task<IEnumerable<ImportProfileDTO>> Handle(GetsByTableIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetProfilesByTableIdAsync(request.TableId);
            return result;
        }
    }
}
