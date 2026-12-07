using DTOs.PdfReportConfiguration;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace ClientAdmin.Api.Controllers
{
    [Route("pdf-report-configurations")]
    [ApiController]
    [Authorize]
    public class PdfReportConfigurationController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        #region GET BY ID

        /// <summary>
        /// Retrieves a PDF Report Configuration by its unique ID.
        /// </summary>
        /// <param name="id">Unique identifier of the configuration.</param>
        /// <returns>Returns the configuration details if available.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _sender.Send(new GetPdfReportConfigurationByIdQuery(id));
            return Ok(result);
        }

        #endregion
        /// <summary>
        /// Retrieves a PDF Report Configuration Get All.
        /// </summary>
        /// <returns>Returns the configuration details if available.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetPdfReportAllQuery()));
        }

        #region LIST

     

        /// <summary>
        /// Retrieves a paginated list of PDF Report Configurations with sorting and filtering.
        /// </summary>
        /// <param name="request">Request object containing pagination and filter options.</param>
        /// <returns>Returns paginated list of configurations.</returns>
        [HttpPost("pdfmapping")]
        public async Task<IActionResult> GetList([FromBody] Request request)
        {
            var result = await _sender.Send(new GetPdfReportConfigurationQuery(request));
            return Ok(result);
        }

        #endregion

        #region CREATE

        /// <summary>
        /// Creates a new PDF Report Configuration.
        /// Accepts file uploads for report templates.
        /// </summary>
        /// <param name="dto">DTO containing configuration details and file uploads.</param>
        /// <returns>Returns the newly generated ID.</returns>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] PRCDto dto)
        {
            var newId = await _sender.Send(new CreatePdfReportConfigurationCommand(dto));
            return Ok(new { id = newId });
        }

        #endregion

        #region UPDATE

        /// <summary>
        /// Updates an existing PDF Report Configuration.
        /// File uploads are optional during update.
        /// </summary>
        /// <param name="dto">DTO containing updated configuration details.</param>
        /// <returns>Returns true if update was successful.</returns>
        [HttpPut]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update([FromForm] PRCDto dto)
        {
            var result = await _sender.Send(new UpdatePdfReportConfigurationCommand(dto));
            return Ok(result);
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes a PDF Report Configuration by its ID.
        /// </summary>
        /// <param name="id">Unique identifier of the configuration to delete.</param>
        /// <returns>Returns true if deletion was successful.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _sender.Send(new DeletePdfReportConfigurationCommand(id));
            return Ok(result);
        }

        #endregion

        #region CONTROL MAPPING

        /// <summary>
        /// Saves the control mapping (entity or query) for a PDF Report Configuration.
        /// </summary>
        /// <param name="dto">DTO containing mapping details.</param>
        /// <returns>Returns true if save was successful.</returns>
        [HttpPost("mapping")]
        public async Task<IActionResult> SaveMapping([FromBody] PRCDto dto)
        {
            var result = await _sender.Send(new SavePdfReportControlMappingCommand(dto));
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all control mappings for a given report ID.
        /// </summary>
        /// <param name="reportId">The report ID to fetch mappings for.</param>
        /// <returns>Returns list of control mappings.</returns>
        [HttpGet("{reportId}/mapping")]
        public async Task<IActionResult> GetMappings(int reportId)
        {
            var result = await _sender.Send(new GetPdfReportControlMappingsQuery(reportId));
            return Ok(new { data = result });
        }

        /// <summary>
        /// Deletes a control mapping by its ID.
        /// </summary>
        /// <param name="id">Unique identifier of the mapping to delete.</param>
        /// <returns>Returns true if deletion was successful.</returns>
        [HttpDelete("mapping/{id}")]
        public async Task<IActionResult> DeleteMapping(int id)
        {
            var result = await _sender.Send(new DeletePdfReportControlMappingCommand(id));
            return Ok(result);
        }

        #endregion

        #region FIELD MAPPING

        /// <summary>
        /// Retrieves all PDF form fields from the uploaded PDF file for a report.
        /// </summary>
        /// <param name="reportId">The report ID to fetch PDF fields for.</param>
        /// <returns>Returns list of PDF field names.</returns>
        [HttpGet("{reportId}/pdf-fields")]
        public async Task<IActionResult> GetPdfFields(int reportId)
        {
            var result = await _sender.Send(new GetPdfFieldsQuery(reportId));
            return Ok(result);
        }

        /// <summary>
        /// Saves a field mapping between a PDF field and an entity/query field.
        /// </summary>
        /// <param name="dto">DTO containing field mapping details.</param>
        /// <returns>Returns the newly generated mapping ID.</returns>
        [HttpPost("field-mapping")]
        public async Task<IActionResult> SaveFieldMapping([FromBody] PRCMappingDto dto)
        {
            var id = await _sender.Send(new SavePdfFieldMappingCommand(dto));
            return Ok(new { id });
        }

        /// <summary>
        /// Retrieves field mappings for a specific tab within a report.
        /// </summary>
        /// <param name="reportId">The report ID.</param>
        /// <param name="tabIndex">Tab index (0 = summary/header, >0 = detail tabs).</param>
        /// <param name="detailEntityId">Optional detail entity ID for filtering.</param>
        /// <param name="detailQueryId">Optional detail query ID for filtering.</param>
        /// <returns>Returns list of field mappings.</returns>
        [HttpGet("{reportId}/field-mapping")]
        public async Task<IActionResult> GetFieldMappings(
            int reportId,
            [FromQuery] int tabIndex = 0,
            [FromQuery] int? detailEntityId = null,
            [FromQuery] int? detailQueryId = null)
        {
            var result = await _sender.Send(
                new GetFieldMappingsByTabQuery(
                    reportId,
                    tabIndex,
                    detailEntityId,
                    detailQueryId));
            return Ok(new { data = result });
        }

        /// <summary>
        /// Paginated + filtered field mappings — POST for clean URL like /links
        /// </summary>
        [HttpPost("{reportId}/field-mapping/pdfcontrolmapping")]
        public async Task<IActionResult> GetFieldMappingsList(
            int reportId,
            [FromBody] FieldMappingRequest request)
        {
            request.ReportId = reportId;
            var result = await _sender.Send(new GetFieldMappingsPagedQuery(request));
            return Ok(result);
        }

        /// <summary>
        /// Deletes a field mapping by its ID.
        /// </summary>
        /// <param name="id">Unique identifier of the field mapping to delete.</param>
        /// <returns>Returns true if deletion was successful.</returns>
        [HttpDelete("field-mapping/{id}")]
        public async Task<IActionResult> DeleteFieldMapping(int id)
        {
            var result = await _sender.Send(new DeletePdfFieldMappingCommand(id));
            return Ok(result);
        }

        #endregion

        #region ENTITY DROPDOWNS

        /// <summary>
        /// Retrieves fields for a specific entity/table by its ID.
        /// </summary>
        /// <param name="tableId">The table/entity ID to fetch fields for.</param>
        /// <returns>Returns list of field definitions.</returns>
        [HttpGet("tables/{tableId}/fields")]
        public async Task<IActionResult> GetTableFields(int tableId)
        {
            var result = await _sender.Send(new GetPdfTableFieldsQuery(tableId));
            return Ok(result);
        }

        #endregion
    }
}