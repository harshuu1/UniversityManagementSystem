using Application.Modules.SSOConfiguration.Queries;
using DTOs.SSOConfiguration;
using Interfaces;
using MediatR;


namespace Application.Modules.SSOConfiguration.Handler;

public class GetSSOConfigurationByIdHandler(ISSOConfiguration repository) : IRequestHandler<GetSSOConfigurationByIdQuery, SSOConfigurationDto>
{
    public async Task<SSOConfigurationDto> Handle(GetSSOConfigurationByIdQuery request, CancellationToken cancellationToken)
    {
        return await repository.GetSSOConfigurationByIdAsync(request.Id);
    }
}