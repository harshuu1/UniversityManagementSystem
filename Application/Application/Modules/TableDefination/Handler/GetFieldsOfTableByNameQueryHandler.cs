using Interfaces;
using MediatR;
using static Application.Modules.TableDefination.Queries.TableDefinationQueries;

namespace Application.Modules.TableDefination.Handler
{
    public class GetFieldsOfTableByNameQueryHandler(ITable repository) :IRequestHandler<GetFieldsOfTableByNameQuery, List<string>>
    {
        private readonly ITable _repository = repository;

        public async Task<List<string>> Handle(GetFieldsOfTableByNameQuery request, CancellationToken cancellationToken)
        {
            var response = await _repository.GetAllFieldsList(request.tableName);
            return response;
        }
    }
}
 