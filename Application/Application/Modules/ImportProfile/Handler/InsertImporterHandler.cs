using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Enums;
using Entities.Models.ImportProfile;
using Interfaces;
using MediatR;

using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;

namespace Application.Modules.ImportProfile.Handler
{
    public class InsertImporterHandler(IImportProfile repository, IMapper mapper) : IRequestHandler<InsertImporterCommand, int>
    {
        private readonly IImportProfile _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(InsertImporterCommand request, CancellationToken cancellationToken)
        {
            var profile = await _repository.GetByIdAsync(request.importProfileFieldMap.ProfileId);
            if (profile == null)
                throw new KeyNotFoundException("Profile not found");

            if (request.importProfileFieldMap.FormFile == null || request.importProfileFieldMap.FormFile.Length == 0)
                throw new ValidationException("File is required");

            var fileName = Path.GetFileName(request.importProfileFieldMap.FormFile.FileName);

            var extension = Path.GetExtension(fileName).ToLower();

            // Determine file type folder
            string fileTypeFolder = extension?.ToLowerInvariant() switch
            {
                ".xlsx" => "xlsx_uploads",
                ".csv" => "csv_uploads",
                null => throw new ValidationException(nameof(extension)),
                _ => "others"
            };


            // Use dynamic folder name, for example from profile.ImportProfileName 
            string dynamicFolderName = profile?.Name ?? "UnknownProfile";


            // Build path: Importprofile/{dynamicFolderName}/xlsx or csv
            if (string.IsNullOrWhiteSpace(dynamicFolderName) || string.IsNullOrWhiteSpace(fileTypeFolder))
            {
                throw new ArgumentException("Folder names must not be null or empty.");
            }

            var folderPath = Path.Combine("wwwroot", "Importprofile", dynamicFolderName, fileTypeFolder);

            Directory.CreateDirectory(folderPath);

            // Save file
            var fullPath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await request.importProfileFieldMap.FormFile.CopyToAsync(stream);
            }

            // Save relative path for DB (without wwwroot)
            // importProfileFieldMap.FileContent = Path.Combine("Importprofile", dynamicFolderName, fileTypeFolder, fileName);

            // Read the file content as byte[]
            using (var ms = new MemoryStream())
            {
                await request.importProfileFieldMap.FormFile.CopyToAsync(ms);
                request.importProfileFieldMap.FileContent = ms.ToArray();
            }
            request.importProfileFieldMap.StatusId = (int)StatusEnum.Pending;
            var importer = _mapper.Map<ImporterModel>(request.importProfileFieldMap);


            var result = await _repository.InsertImporter(importer);
            return result;
        }
    }
}
