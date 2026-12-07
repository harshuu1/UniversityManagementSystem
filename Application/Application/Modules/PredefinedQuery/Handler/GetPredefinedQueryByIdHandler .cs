using AutoMapper;
using DTOs.PredefindQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetPredefinedQueryByIdHandler(
        IPredefinedQueryRepository repository,
        IMapper mapper
    ) : IRequestHandler<GetPredefinedQueryById, PredefinedQueryDto>
    {
        private readonly IPredefinedQueryRepository _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<PredefinedQueryDto> Handle(GetPredefinedQueryById request, CancellationToken cancellationToken)
        {
            var model = await _repository.GetById(request.Id);

            if (model == null)
                throw new KeyNotFoundException("Predefined Query not found");

            // Model → DTO
            return _mapper.Map<PredefinedQueryDto>(model);
        }
    }
}
