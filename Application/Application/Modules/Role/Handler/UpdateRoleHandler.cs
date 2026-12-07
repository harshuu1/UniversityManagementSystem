using Application.Modules.Role.Commands;
using AutoMapper;
using Entities.Models.Role;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Modules.Role.Handler
{
    public class UpdateRoleHandler(IRole repository, IMapper mapper) : IRequestHandler<UpdateRoleCommand, bool>
    {
        private readonly IRole _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            // DashboardProfileId validation
            if (request.Role.DashboardProfileId <= 0)
                throw new ValidationException("DashboardProfileId is required");

            // Duplicate role name check (exclude current role)
            if (await _repository.IsRoleExistsAsync(request.Role.Name,request.Role.ID!))
            {
                throw new ValidationException(
                    $"Role with name '{request.Role.Name}' already exists."
                );
            }

            var Role = _mapper.Map<RoleModel>(request.Role);
            return await _repository.Update(Role);
        }
    }
}
