using DTOs.ImportProfile;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;
using static Application.Modules.ImportProfile.Queries.ImportProfileQueries;


namespace ClientAdmin.Api.Controllers
{
    [Route("tables/import-profiles")]
    [ApiController]
    public class ImportProfileController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES


        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Get ImportProfile By Table.
        /// </summary>
        /// <param name="tableId">Table ID to get Import Profile.</param>
        [HttpGet("/tables/{tableId}/import-profiles")]
        public async Task<IActionResult> GetByTableId(int tableId)
        {
            return Ok(await _sender.Send(new GetsByTableIdQuery(tableId)));

        }
        /// <summary>
        /// Get Fields For Import Profile By Table.
        /// </summary>
        /// <param name="tableId">Table ID to get Import Profile Fields.</param>
        [HttpGet("{tableId}/fields")]
        public async Task<IActionResult> GetFieldsByTableId(int tableId)
        {
            return Ok(await _sender.Send(new GetFieldsByTableIdQuery(tableId)));
        }

        /// <summary>
        /// Get Import Profile By ID.
        /// </summary>
        /// <param name="id"> ID to get Import Profile.</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetByIdQuery(id)));
        }

        /// <summary>
        /// Get Importer By ID.
        /// </summary>
        /// <param name="id"> ID to get Importer.</param>
        /// <param name="request">The Get importer data.</param>
        [HttpPost("/importers/{id}")]
        public async Task<IActionResult> GetImporter(Request request, int id)
        {
            return Ok(await _sender.Send(new GetImporterQuery(request, id)));
        }
        #endregion

        #region Post & Put




        /// <summary>
        /// Insert Mapping Fields For Import Profile .
        /// </summary>


        [HttpPost("field-mappings")]
        public async Task<IActionResult> InsertImporter([FromForm] ImporterDTO importProfileFieldMap)
        {
            return Ok(await _sender.Send(new InsertImporterCommand(importProfileFieldMap)));
        }

        /// <summary>
        /// Creates a new ImportProfile.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(ImportProfileDTO importProfile)
        {
            return Ok(await _sender.Send(new CreateCommand(importProfile)));
        }

        /// <summary>
        /// Updates a ImportProfile by ID.
        /// </summary>
        /// <param name="id">ImportProfile ID to update.</param>
        /// <param name="importProfile">The updated import profile data.</param>

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ImportProfileDTO importProfile)
        {
            if (importProfile.Id <= 0)
                return BadRequest("Invalid ID.");

            return Ok(await _sender.Send(new UpdateCommand(importProfile)));
        }


        #endregion


        #region Delete

        /// <summary>
        /// Delete ImportProfile by ID.
        /// </summary>
        /// <param name="id">ImportProfile ID to delete.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _sender.Send(new DeleteCommand(id)));
        }


        #endregion

        #region Download File

        /// <summary>
        /// Download Rejected File.
        /// </summary>
        [HttpGet("/download-file/{id}/{type}")]
        public async Task<IActionResult> DownloadFile(int id, string type)
        {
            return await _sender.Send(new DownloadRejectionOrMainFileCommand(id, type));
        }


        /// <summary>
        /// Download  File..
        /// </summary>

        [HttpGet("download/{fileType}/{profileName}/{type}/{profileId}")]
        public async Task<IActionResult> DownloadProfileFile(string fileType, string profileName, string type, int profileId)
        {
            return await _sender.Send(new DownloadExcelorCsvCommand(fileType, profileName, type, profileId));
        }



        #endregion




        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetById(int id)
        //{
        //    var profile = await _importProfileRepository.GetByIdAsync(id);
        //    if (profile == null)
        //        return NotFound();

        //    return Ok(profile);
        //}













        //[HttpGet("downloadExcel/{profileName}")]
        //public async Task<IActionResult> DownloadExcelProfile(string profileName)
        //{
        //    Console.WriteLine($"?? Received profileName: '{profileName}'");
        //    var profile = await _importProfileRepository.GetByNameAsync(profileName);
        //    if (profile == null)
        //        return NotFound();

        //    string sanitizedName = string.Concat(profileName.Where(c => !System.IO.Path.GetInvalidFileNameChars().Contains(c)));
        //    string filePath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "wwwroot", "ImportProfileExcelSheets", sanitizedName + ".xlsx");

        //    if (!System.IO.File.Exists(filePath))
        //        return NotFound();

        //    byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        //    return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", sanitizedName + ".xlsx");
        //}

        //[HttpGet("downloadCsv/{profileName}")]
        //public async Task<IActionResult> DownloadCsvProfile(string profileName)
        //{
        //    var profile = await _importProfileRepository.GetByNameAsync(profileName);
        //    if (profile == null)
        //        return NotFound();

        //    string sanitizedName = string.Concat(profileName.Where(c => !System.IO.Path.GetInvalidFileNameChars().Contains(c)));
        //    string filePath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "wwwroot", "ImportProfileCVSSheets", sanitizedName + ".csv");

        //    if (!System.IO.File.Exists(filePath))
        //        return NotFound();

        //    byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        //    return File(fileBytes, "text/csv", sanitizedName + ".csv");
        //}      



        //[HttpGet("downloadExcel/{id}")]
        //public async Task<IActionResult> DownloadExcel(int id)
        //{
        //    using (var connection = _context.CreateConnection())
        //    {

        //        try
        //        {
        //            var profile = await _importProfileRepository.GetImportProfileById(id);
        //            if (profile == null)
        //            {
        //                return NotFound($"Import profile with ID {id} not found.");
        //            }

        //            string safeProfileName = $"{profile.Name}".Replace(" ", "_"); // Make sure it's a valid filename
        //            string fileName = $"{safeProfileName}.xlsx";
        //            string filePath = Path.Combine(_excelFolderPath, fileName);

        //            if (!System.IO.File.Exists(filePath))
        //            {
        //                return NotFound($"Excel template for profile '{profile.Name}' not found.");
        //            }

        //            var memory = new MemoryStream();
        //            using (var stream = new FileStream(filePath, FileMode.Open))
        //            {
        //                await stream.CopyToAsync(memory);
        //            }
        //            memory.Position = 0;

        //            return File(memory, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //            //  return File(memory,"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName); // e.g., CustomerTemplate.xlsx

        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, ex.Message);
        //        }
        //    }
        //}
        //[HttpGet("downloadCsv/{id}")]
        //public async Task<IActionResult> DownloadCsv(int id)
        //{
        //    try
        //    {
        //        using (var connection = _context.CreateConnection())
        //        {

        //            await _importProfileRepository.GenerateCsvTemplate(id);

        //            var profile = await _importProfileRepository.GetImportProfileById(id);
        //            if (profile == null)
        //            {
        //                return NotFound($"Import profile with ID {id} not found.");
        //            }
        //            if (string.IsNullOrWhiteSpace(profile.Name))
        //            {
        //                return BadRequest("Profile name is missing or invalid.");
        //            }
        //            string safeProfileName = profile.Name.Replace(" ", "_");
        //            string fileName = $"{safeProfileName}.csv";
        //            string filePath = Path.Combine(_csvFolderPath, fileName);

        //            if (!System.IO.File.Exists(filePath))
        //            {
        //                return NotFound($"CSV template for profile '{profile.Name}' not found.");
        //            }

        //            var memory = new MemoryStream();
        //            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        //            {
        //                await stream.CopyToAsync(memory);
        //            }
        //            memory.Position = 0;

        //            return File(memory, "text/csv", fileName);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"An error occurred: {ex.Message}");
        //    }
        //}




    }

}

