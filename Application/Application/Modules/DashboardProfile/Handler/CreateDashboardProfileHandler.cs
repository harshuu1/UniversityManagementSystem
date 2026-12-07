using AutoMapper;
using Entities.Models.DashboardProfile;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.DashboardProfile.Commands.DashboardProfileCommands;

namespace Application.Modules.DashboardProfile.Handler
{
    public class CreateDashboardProfileHandler(IDashboardProfile repository, IMapper mapper) : IRequestHandler<CreateDashboardProfileCommand, int>
    {
        private readonly IDashboardProfile _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateDashboardProfileCommand request, CancellationToken cancellationToken)
        {
            // Duplicate name check
            if (await _repository.IsDashboardProfileExistsAsync(
                    request.Profile.Name, 0))
            {
                throw new ValidationException(
                    $"Dashboard Profile with name '{request.Profile.Name}' already exists."
                );
            }


            var dashboard = _mapper.Map<DashboardProfileModel>(request.Profile);
            return await _repository.Create(dashboard);
        }
    }

}
