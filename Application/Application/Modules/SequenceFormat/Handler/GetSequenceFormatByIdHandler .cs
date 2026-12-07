using DTOs.SequenceFormat;
using Entities.Models.SequenceFormat;
using Interfaces;
using MediatR;
using static Application.Modules.SequenceFormat.Queries.SequenceFormatQueries;


using AutoMapper;

public class GetSequenceFormatByIdHandler
    : IRequestHandler<GetSequenceFormatByIdQuery, SequenceFormatDTO?>
{
    private readonly ISequenceFormat _repository;
    private readonly IMapper _mapper;

    public GetSequenceFormatByIdHandler(
        ISequenceFormat repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SequenceFormatDTO?> Handle(
        GetSequenceFormatByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetById(request.Id);
        return _mapper.Map<SequenceFormatDTO>(entity);
    }
}
