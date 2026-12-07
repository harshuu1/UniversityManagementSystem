using DTOs.ImportProfile;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Modules.ImportProfile.Commands
{
    public class ImportProfileCommands
    {
        public sealed record InsertImporterCommand(ImporterDTO importProfileFieldMap) : IRequest<int>;
        public sealed record CreateCommand(ImportProfileDTO importProfile) : IRequest<int>;
        public sealed record UpdateCommand(ImportProfileDTO importProfile) : IRequest<int>;
        public sealed record DeleteCommand(int id) : IRequest<int>;
        public sealed record DownloadRejectionOrMainFileCommand(int id, string type) : IRequest<IActionResult>;
        public sealed record DownloadExcelorCsvCommand(string fileType, string profileName, string type, int profileId) : IRequest<IActionResult>;
    }
}
