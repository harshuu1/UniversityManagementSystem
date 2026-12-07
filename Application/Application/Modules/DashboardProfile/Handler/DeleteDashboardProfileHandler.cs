using Interfaces;
using MediatR;
using static Application.Modules.DashboardProfile.Commands.DashboardProfileCommands;

namespace Application.Modules.DashboardProfile.Handler
{
    public class DeleteDashboardProfileHandler(IDashboardProfile repository) : IRequestHandler<DeleteDashboardProfileCommand, bool>
    {
        private readonly IDashboardProfile _repository = repository;

        public async Task<bool> Handle(DeleteDashboardProfileCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }

}
