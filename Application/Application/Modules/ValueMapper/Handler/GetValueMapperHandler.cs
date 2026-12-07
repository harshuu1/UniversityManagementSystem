using AutoMapper;
using DTOs.ValueMapper;
using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.ValueMapper.Queries.GetValueMapperQueries;

namespace Application.Modules.ValueMapper.Handler
{
    public class GetValueMapperHandler(IValueMapper repository, IMapper mapper) : IRequestHandler<GetValuesMapper, Dictionary<int, int>>
    {
        private readonly IValueMapper _repository = repository;
        public async Task<Dictionary<int, int>> Handle(GetValuesMapper request, CancellationToken cancellationToken)
        {
            var valueMapper = mapper.Map<ValueMapperDTO>(request.valueMapper);

            var response = await _repository.GetValueMapperAsync(valueMapper);

            return (request.valueMapper.selectedIds ?? Enumerable.Empty<int>())
             .Select(id => new { OrderID = id, Index = response.IndexOf(id) })
             .Where(x => x.Index != -1)
             .ToDictionary(x => x.OrderID, x => x.Index);
        }
            //return response;
    }
}

