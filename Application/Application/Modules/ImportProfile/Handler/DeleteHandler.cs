
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Hosting;

using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;

namespace Application.Modules.ImportProfile.Handler
{
    public class DeleteHandler(IImportProfile repository, IHostingEnvironment environment) : IRequestHandler<DeleteCommand, int>
    {
        private readonly IImportProfile _repository = repository;
        private readonly string _excelFolderPath = Path.Combine(environment.ContentRootPath, "ImportProfileExcelSheets");
        private readonly string _csvFolderPath = Path.Combine(environment.ContentRootPath, "ImportProfileCVSSheets");

        public async Task<int> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            // 1️⃣ Get profile before deletion
            var profile = await _repository.GetById(request.id);

            if (profile == null)
                throw new KeyNotFoundException("Import profile not found.");

            // 2️⃣ Delete from DB
            int deletedId = await _repository.Delete(request.id);

            // 3️⃣ Delete Excel & CSV files (if exist)
            string excelPath = Path.Combine(_excelFolderPath, $"{profile.Name}.xlsx");
            string csvPath = Path.Combine(_csvFolderPath, $"{profile.Name}.csv");

            if (File.Exists(excelPath))
                File.Delete(excelPath);

            if (File.Exists(csvPath))
                File.Delete(csvPath);

            return deletedId;
        }
    }
}
