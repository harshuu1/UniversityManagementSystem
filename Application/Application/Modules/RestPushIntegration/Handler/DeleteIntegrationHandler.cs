using Interfaces;
using MediatR;
using static Application.Modules.AppSetting.Commands.AppSettingCommands;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class DeleteIntegrationHandler(IRestPushIntegration _repository) : IRequestHandler<DeleteIntegrationCommand, bool>
    {
        public async Task<bool> Handle(DeleteIntegrationCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteIntegration(request.Id);

        }
    }

}
