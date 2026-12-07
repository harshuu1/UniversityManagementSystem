using DTOs.ImportProfile;
using Interfaces;
using MediatR;
using static Application.Modules.ImportProfile.Queries.ImportProfileQueries;

namespace Application.Modules.ImportProfile.Handler
{
    public class GetFieldsByTableIdHandler(IImportProfile repository) : IRequestHandler<GetFieldsByTableIdQuery, IEnumerable<FieldDefinitionDTO>>
    {
        private readonly IImportProfile _repository = repository;

        public async Task<IEnumerable<FieldDefinitionDTO>> Handle(GetFieldsByTableIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetFieldsByTableId(request.TableId);
            return result;
        }
    }
}
