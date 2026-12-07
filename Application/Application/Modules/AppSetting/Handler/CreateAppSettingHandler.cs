using AutoMapper;
using Entities.Models.AppSetting;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.AppSetting.Commands.AppSettingCommands;

namespace Application.Modules.AppSetting.Handler
{
    public class CreateAppSettingHandler(IAppSetting _repository, IMapper _mapper) : IRequestHandler<CreateAppSettingCommand, int>
    {
        
        public async Task<int> Handle(CreateAppSettingCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.IsAppSettingExistsAsync(request.AppSetting.Name, 0))
            {
                throw new ValidationException(
                    $"App Setting with name '{request.AppSetting.Name}' already exists."
                );
            }

            if (request.AppSetting.value <= 0)
            {
                throw new ValidationException("Invalid value. Only numeric values are allowed.");
            }

            var appsetting = _mapper.Map<AppSettingModel>(request.AppSetting);
            return await _repository.Create(appsetting);
        }
    }
}