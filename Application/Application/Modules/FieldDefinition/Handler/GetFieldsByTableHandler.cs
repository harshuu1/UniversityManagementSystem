using DTOs.FieldDefination;
using Entities.Models.FieldDefination;
using Interfaces;
using MediatR;
using System.Linq;

using static Application.Modules.FieldDefinition.Queries.FieldDefinitionQueries;

namespace Application.Modules.FieldDefinition.Handler
{
    public class GetFieldsByTableHandler(IFieldDefination repository) : IRequestHandler<GetFieldsByTableQuery, IEnumerable<FieldDefinitionDto>>
    {
        private readonly IFieldDefination _repository = repository;

        public async Task<IEnumerable<FieldDefinitionDto>> Handle(GetFieldsByTableQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetNamesByTableId(request.TableId);
            return result.ToList();
        }
    }
}