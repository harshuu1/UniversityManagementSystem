using Interfaces;
using MediatR;
using static Application.Modules.Kpi.Commands.KpiCommands;

namespace Application.Modules.Kpi.Handler
{
    public class DeleteKpiHandler(IKpi repository) : IRequestHandler<DeleteKpiCommand, bool>
    {
        private readonly IKpi _repository = repository;

        public async Task<bool> Handle(DeleteKpiCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }
}
