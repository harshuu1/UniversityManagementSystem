using DTOs.ValueMapper;
using Entities.Models.ValueMapper;
using MediatR;

namespace Application.Modules.ValueMapper.Queries
{
    public class GetValueMapperQueries
    {
        public sealed record GetValuesMapper(ValueMapperDTO valueMapper) : IRequest<Dictionary<int, int>>;
    }
}
