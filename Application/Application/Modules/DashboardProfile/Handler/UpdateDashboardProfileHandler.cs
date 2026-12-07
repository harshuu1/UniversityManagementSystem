using AutoMapper;
using Entities.Models.DashboardProfile;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.DashboardProfile.Commands.DashboardProfileCommands;

namespace Application.Modules.DashboardProfile.Handler
{
    public class UpdateDashboardProfileHandler(IDashboardProfile repository, IMapper mapper) : IRequestHandler<UpdateDashboardProfileCommand, bool>
    {
        private readonly IDashboardProfile _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateDashboardProfileCommand request, CancellationToken cancellationToken)
        {

            if (await _repository.IsDashboardProfileExistsAsync(request.Profile.Name,request.Profile.Id))
            {
                throw new ValidationException(
                    $"Dashboard Profile with name '{request.Profile.Name}' already exists."
                );
            }

            var dashboard = _mapper.Map<DashboardProfileModel>(request.Profile);
            return await _repository.Update(dashboard);

        }
    }

}
