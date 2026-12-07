using DTOs.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

public class GetResourceStringByIdHandler(IResourceString repository) : IRequestHandler<GetResourceStringByIdQuery, ResourceStringDto>
{
    private readonly IResourceString _repository = repository;

    public async Task<ResourceStringDto> Handle(GetResourceStringByIdQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.GetById(request.Id);

        if (data == null)
            throw new KeyNotFoundException($"ResourceString with id {request.Id} not found.");

        return data;
    }
}
