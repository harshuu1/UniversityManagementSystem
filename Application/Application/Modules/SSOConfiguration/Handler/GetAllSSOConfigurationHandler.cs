using Application.Modules.SSOConfiguration.Queries;
using Entities.Models.SSOConfiguration;
using Interfaces;
using MediatR;

namespace Application.Modules.SSOConfiguration.Handler;

public class GetAllSSOConfigurationHandler(ISSOConfiguration repository) : IRequestHandler<GetAllSSOConfigurationQuery, List<SSOConfigurationModel>>
{
    public async Task<List<SSOConfigurationModel>> Handle(GetAllSSOConfigurationQuery request, CancellationToken cancellationToken)
    {
        return await repository.GetAllSSOConfigurationAsync();
    }
       
}
