using AutoMapper;
using Entities.Models.AppSetting;
using Entities.Models.EmailTemplate;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.AppSetting.Commands.AppSettingCommands;

namespace Application.Modules.AppSetting.Handler
{
    public class UpdateAppSettingHandler(IAppSetting _repository, IMapper _mapper) : IRequestHandler<UpdateAppSettingCommand, bool>
    {

        public async Task<bool> Handle(UpdateAppSettingCommand request, CancellationToken cancellationToken)
        {

            if (await _repository.IsAppSettingExistsAsync(request.AppSetting.Name,request.AppSetting.ID))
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
            return await _repository.Update(appsetting);
        }
    }
}