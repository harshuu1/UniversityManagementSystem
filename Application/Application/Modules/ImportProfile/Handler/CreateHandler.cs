using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.ImportProfile;
using Interfaces;
using MediatR;
using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;


namespace Application.Modules.ImportProfile.Handler
{
    public class CreateHandler(IImportProfile repository, IMapper mapper) : IRequestHandler<CreateCommand, int>
    {
        private readonly IImportProfile _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateCommand request, CancellationToken cancellationToken)
        {
            var profile = request.importProfile;

            if (profile == null)
                throw new ValidationException("Import Profile cannot be null.");

            if (string.IsNullOrWhiteSpace(profile.Name))
                throw new ValidationException("Profile name is required.");
            if(profile.ProfileFields.Count==0)
                throw new ValidationException("Profile field is required.");

            bool isDuplicate = await _repository.IsDuplicate(profile.Name);

            if (isDuplicate)
                throw new ValidationException($"Import profile '{profile.Name}' already exists.");

            var importprofile = _mapper.Map<ImportProfileModel>(profile);

            int profileId = await _repository.Create(importprofile);

            if (profile.ProfileFields != null && profile.ProfileFields.Any())
            {
                int tabIndex = 1;

                foreach (var field in profile.ProfileFields)
                {
                    // Fetch missing FieldName
                    string? fieldName = field.FieldName;

                    if (string.IsNullOrEmpty(fieldName))
                    {
                        fieldName = await _repository.GetFieldName(field.FieldId, profile.TableId)
                                    ?? "Unknown Field";
                    }

                    // Fetch missing FieldId
                    int fieldId = field.FieldId;

                    if (fieldId <= 0)
                    {
                        fieldId = await _repository.GetFieldId(fieldName, profile.TableId)
                                  ?? 0;
                    }

                    await _repository.InsertImportProfileField(new ImportProfileFieldModel
                    {
                        ProfileId = profileId,
                        FieldId = fieldId,
                        FieldName = fieldName,
                        TabIndex = tabIndex++,
                        CREATEDBY = importprofile.CREATEDBY,
                        CREATEDDATE = importprofile.CREATEDDATE



                    });
                }
            }

            return profileId;
        }
    }
}
