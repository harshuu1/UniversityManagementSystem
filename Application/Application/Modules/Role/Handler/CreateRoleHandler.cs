using System.ComponentModel.DataAnnotations;
using Application.Modules.Role.Commands;
using AutoMapper;
using Entities.Models.Role;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class CreateRoleHandler(IRole repository, IMapper mapper)
        : IRequestHandler<CreateRoleCommand, int>
    {
        private readonly IRole _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.IsRoleExistsAsync(request.Role.Name, 0))
            {
                throw new ValidationException(
                    $"Role with name '{request.Role.Name}' already exists."
                );
            }

            // DashboardProfileId validation
            if (request.Role.DashboardProfileId <= 0)
                throw new ValidationException("DashboardProfileId is required");

            if ((request.Role.Name ?? "")
                .Contains("superadmin", StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("superadmin already exists!");

            var Role = _mapper.Map<RoleModel>(request.Role);
            return await _repository.Create(Role);
        }
    }
}
