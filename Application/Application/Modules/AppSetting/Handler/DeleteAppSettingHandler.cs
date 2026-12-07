using Interfaces;
using MediatR;
using static Application.Modules.AppSetting.Commands.AppSettingCommands;

namespace Application.Modules.AppSetting.Handler
{
    public class DeleteAppSettingHandler(IAppSetting repository) : IRequestHandler<DeleteAppSettingCommand, bool>
    {
        private readonly IAppSetting _repository = repository;

        public async Task<bool> Handle(DeleteAppSettingCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
             
        }
    }
}