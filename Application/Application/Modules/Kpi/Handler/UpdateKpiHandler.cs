using AutoMapper;
using Entities.Models.Kpi;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Kpi.Commands.KpiCommands;

namespace Application.Modules.Kpi.Handler
{
    public class UpdateKpiHandler(IKpi repository, IMapper mapper) : IRequestHandler<UpdateKpiCommand, bool>
    {
        private readonly IKpi _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateKpiCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.IsKpiExistsAsync(request.Kpi.DisplayName, request.Kpi.Id!.Value))
            {
                throw new ValidationException(
                    $"KPI with name '{request.Kpi.DisplayName}' already exists."
                );
            }

            // Threshold vs GoalValue validation
            if (request.Kpi.Threshold >= request.Kpi.GoalValue)
            {
                throw new ValidationException(
                    "Threshold must be less than Goal Value."
                );
            }

            // GoalValue validation
            if (request.Kpi.GoalValue <= 0)
            {
                throw new ValidationException(
                    "Goal Value must be greater than 0."
                );
            }

            // Threshold validation
            if (request.Kpi.Threshold <= 0)
            {
                throw new ValidationException(
                    "Threshold must be greater than 0."
                );
            }

            // PredefinedQueryId validation
            if (request.Kpi.PredefinedQueryId <= 0)
            {
                throw new ValidationException(
                    "PredefinedQueryId must be greater than 0."
                );
            }

            var model = _mapper.Map<KpiModel>(request.Kpi); // DTO  Model

            return await _repository.Update(model);
        }
    }
}
