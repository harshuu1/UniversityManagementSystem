using DTOs.RestPushIntegration;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetTableIdFromHeaderHandler(IRestPushIntegration _repository)
            : IRequestHandler<GetTableIdFromHeaderQuery, GetTableIdFromHeaderDTO?>
    {
      public async Task<GetTableIdFromHeaderDTO?> Handle(GetTableIdFromHeaderQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetTableIdFromHeader(request.Id);
        }
    }
}