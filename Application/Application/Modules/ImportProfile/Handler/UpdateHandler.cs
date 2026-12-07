using System.ComponentModel.DataAnnotations;
using AutoMapper;
using DTOs.ImportProfile;
using Entities.Models.ImportProfile;
using Interfaces;
using MediatR;

using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;


namespace Application.Modules.ImportProfile.Handler
{
    public class UpdateHandler(IImportProfile repository, IMapper mapper) : IRequestHandler<UpdateCommand, int>
    {
        private readonly IImportProfile _repository = repository;
        private readonly IMapper _mapper = mapper;
        public async Task<int> Handle(UpdateCommand request, CancellationToken cancellationToken)
        {
            var model = request.importProfile;

            if (model == null)
                throw new ArgumentException("Model cannot be null.");

            if (string.IsNullOrWhiteSpace(model.Name))
                throw new ValidationException("Profile name is required.");
            if (model.ProfileFields.Count == 0)
                throw new ValidationException("Profile field is required.");

            bool isDuplicate = await _repository.IsDuplicate(model.Name, model.Id);
            if (isDuplicate)
                throw new ValidationException($"Profile '{model.Name}' already exists.");

      
            var importprofile = _mapper.Map<ImportProfileModel>(model);
            await _repository.Update(importprofile);

            await _repository.DeleteImportProfileFields(model.Id);

            if (model.ProfileFields != null && model.ProfileFields.Any())
            {
                int tabIndex = 1;

                foreach (var field in model.ProfileFields)
                {
                    string fieldName = field.FieldName!;

                    if (string.IsNullOrEmpty(fieldName))
                    {
                        fieldName = await _repository.GetFieldName(field.FieldId, model.TableId)
                                  ?? "Unknown Field";
                    }

                    int finalTab = (field.TabIndex.GetValueOrDefault() > 0)
       ? field.TabIndex!.Value
       : tabIndex++;

                    var dto = new ImportProfileFieldDTO
                    {
                        ProfileId = model.Id,
                        FieldId = field.FieldId,
                        FieldName = fieldName,
                        TabIndex = finalTab

                    };

                    var entity = _mapper.Map<ImportProfileFieldModel>(dto);
                    await _repository.InsertImportProfileField(entity);
                }
            }

            return model.Id;
        }
    }
}
