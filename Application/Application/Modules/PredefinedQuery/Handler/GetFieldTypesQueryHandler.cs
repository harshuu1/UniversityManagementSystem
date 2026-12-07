using Entities.Models.FieldDefination;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetFieldTypesQueryHandler(IPredefinedQueryRepository repository) : IRequestHandler<GetFieldTypesQuery, IEnumerable<FieldTypeModel>>
    {
        private readonly IPredefinedQueryRepository _repository = repository;

        public async Task<IEnumerable<FieldTypeModel>> Handle(GetFieldTypesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetFieldTypes();
        }
    }
}
