using DTOs.XmlIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Reflection;
using System.Xml;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;
using static Entities.Models.FileIntegration.FileIntegrationHeaderModel;


namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("integrations/xml")]
    [ApiController]
    public class XmlIntegrationController(ISender sender, ILogger<XmlIntegrationController> logger) : ControllerBase
    {
        #region =============== MEMBER VARIABLE ===============

        private readonly ISender _sender = sender;
        private readonly ILogger<XmlIntegrationController> _logger = logger;

        #endregion

        #region =============== Create Operation for Header And Detail ===============
        /// <summary>
        /// Creates or updates an XML Integration Header.
        /// </summary>
        [HttpPost("header-configuration")]
        public async Task<IActionResult> CreateHeader([FromBody] XmlIntegrationHeaderDTO dto)
        {
            return Ok(await _sender.Send(new AddXmlIntegrationCommand(dto)));
        }

        /// <summary>
        /// Creates or updates an XML Integration Detail configuration.
        /// </summary>
        [HttpPost("detail-configuration")]
        [HttpPut("detail-configurations")]
        public async Task<IActionResult> SaveDetail([FromBody] XmlIntegrationDetailDTO dto)
        {
            return Ok(await _sender.Send(new CreateXmlIntegrationDetailCommand(dto)));
        }
        #endregion

        #region =============== Get Data ===============
        /// <summary>
        /// Retrieves all XML Integration header records.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _sender.Send(new GetAllXmlIntegrationQuery());
            return Ok(items);
        }

        #region Now Not Use
        //[HttpPost("fileColumns")]
        //public async Task<IActionResult> GetFileColumns([FromBody] FileColumnsRequest request)
        //{
        //    if (request == null)
        //        return BadRequest("Request body is missing.");

        //    if (string.IsNullOrEmpty(request.FileName))
        //        return BadRequest("File name is missing.");

        //    if (string.IsNullOrEmpty(request.NetworkFolder) && string.IsNullOrEmpty(request.SFTPFolder))
        //        return BadRequest("Folder path is missing.");

        //    try
        //    {
        //        string folderPath = !string.IsNullOrEmpty(request.NetworkFolder)
        //            ? request.NetworkFolder
        //            : request.SFTPFolder!;

        //        string filePath = Path.Combine(folderPath, request.FileName);

        //        if (!System.IO.File.Exists(filePath))
        //            return NotFound("File not found.");

        //        string extension = Path.GetExtension(filePath).ToLowerInvariant();
        //        if (extension != ".xml")
        //            return BadRequest("Only .xml files are supported.");

        //        var columns = await Task.Run(() =>
        //        {
        //            var list = new List<string>();
        //            var xmlDoc = new XmlDocument();
        //            xmlDoc.Load(filePath);

        //            var firstElement = xmlDoc.DocumentElement;
        //            if (firstElement?.FirstChild is XmlNode firstChild)
        //            {
        //                foreach (XmlNode node in firstChild.ChildNodes)
        //                {
        //                    if (node.NodeType == XmlNodeType.Element)
        //                        list.Add(node.Name);
        //                }

        //                if (firstChild.Attributes != null)
        //                {
        //                    foreach (XmlAttribute attr in firstChild.Attributes)
        //                        list.Add($"@{attr.Name}");
        //                }
        //            }

        //            return list;
        //        });

        //        if (columns == null || columns.Count == 0)
        //            return BadRequest("No valid columns found in the XML file.");

        //        return Ok(columns);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(ex, "Exception in {Method} | RequestId: {RequestId}",
        //            MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod",
        //            HttpContext?.TraceIdentifier ?? "N/A");

        //        return StatusCode(500, "Error while reading XML file.");
        //    }
        //}
        #endregion
        #endregion

        #region =============== Delete Operation ===============
        /// <summary>
        /// Deletes an XML Integration header by ID.
        /// </summary>
        [HttpDelete("header-configurations/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _sender.Send(new DeleteXmlIntegrationCommand(id)));
        }

        /// <summary>
        /// Deletes a specific XML Integration detail by ID.
        /// </summary>
        [HttpDelete("detail-configurations/{id}")]
        public async Task<IActionResult> DeleteDetail(int id)
        {
            return Ok(await _sender.Send(new DeleteDetailXmlIntegrationCommand(id)));
        }
        /// <summary>
        /// Deletes all details associated with a specific header configuration.
        /// </summary>
        [HttpDelete("header-configurations/{id}/detail-configurations")]
        public async Task<IActionResult> DeleteDetailByHeaderConfiguration(int id)
        {
            return Ok(await _sender.Send(new DeleteDetailByHeaderConfigurationIDCommand(id)));
        }
        #endregion

        #region =============== Get By Id ===============
        /// <summary>
        /// Retrieves an XML Integration header by its ID.
        /// </summary>
        [HttpGet("header-configurations/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetXmlIntegrationByIdQuery(id)));
        }

        /// <summary>
        /// Searches XML Integrations using filters.
        /// </summary>
        [HttpPost("header-configurations")]
        public async Task<ActionResult<Response>> Search([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetXmlIntegrationQuery(request)));
        }

        /// <summary>
        /// Retrieves detail configuration records for a given header.
        /// </summary>
        [HttpPost("detail-configurations")]
        public async Task<IActionResult> GetDetailConfigurations([FromBody] Request request, [FromQuery] int headerId)
        {
            return Ok(await _sender.Send(new GetDetailConfigurationsXmlIntegrationQuery(request, headerId)));
        }

        //TODO : Not Used
       
        //[HttpGet("GetDetailXmlIntegrationUsage/{id}")]
        //public async Task<IActionResult> GetDetailXmlIntegrationUsage(int id)
        //{
        //    return Ok(await _sender.Send(new GetDetailXmlIntegrationUsage(id)));
        //}

        /// <summary>
        /// Retrieves XML detail record by header configuration ID.
        /// </summary>
        [HttpGet("header-configurations/{id:int}/detail-configurations")]
        public async Task<IActionResult> GetXmlDetailById(int id)
        {
            return Ok(await _sender.Send(new GetXmlDetailByIdQuery(id)));
        }

        //TODO : Not Used
       
        //[Authorize]
        //[HttpPost("SaveIntegrationFrameworkSettings")]
        //public async Task<IActionResult> SaveIntegrationFrameworkSettings([FromQuery] bool isUseDedicatedIntegrationFramework)
        //{
        //    return Ok(await _sender.Send(new SaveIntegrationFrameworkSettingsCommand(isUseDedicatedIntegrationFramework)));
        //}
    #endregion

    #region =============== ENTITY & FIELD OPERATIONS ===============
        /// <summary>
        /// Retrieves fields for a given table ID.
        /// </summary>
        [HttpGet("detail-configurations/{tableId}")]
        public async Task<IActionResult> GetFieldsByTableName(int tableId)
        {
            return Ok(await _sender.Send(new GetFieldsByTableIdForIntegrationQuery(tableId)));
        }
        //TODO : Not Used
       
        //[HttpGet("entity")]
        //public async Task<IActionResult> GetEntity()
        //{
        //    return Ok(await _sender.Send(new GetEntityForIntegration()));
        //}

        /// <summary>
        /// Retrieves detail tables associated with a given table ID.
        /// </summary>
        [HttpGet("detail-configurations/detail-tables/{tableId}")]
        public async Task<IActionResult> GetDetailTable(int tableId)
        {
            return Ok(await _sender.Send(new GetDetailTableQuery(tableId)));
        }

        /// <summary>
        /// Retrieves header entity details by header ID.
        /// </summary>
        [HttpGet("header-configurations/{headerId}/entity")]
        public async Task<IActionResult> GetHeaderEntity(int headerId)
        {
            return Ok(await _sender.Send(new GetEntityByIdQuery(headerId)));
        }
        /// <summary>
        /// Retrieves all detail entities for a header ID.
        /// </summary>
        [HttpGet("detail-configurations/{headerId}/detail-entity")]
        public async Task<IActionResult> GetDetailEntities(int headerId)
        {
            return Ok(await _sender.Send(new GetdetailEntityByIdQuery(headerId)));
        }
        #endregion

    #region =============== Update Header ===============
        /// <summary>
        /// Updates an existing XML Integration header.
        /// </summary>
        [HttpPut("header-configurations")]
        public async Task<IActionResult> UpdateHeader([FromRoute] int id, [FromBody] XmlIntegrationHeaderDTO dto)
        {
            return Ok(await _sender.Send(new UpdateXmlIntegrationCommand(dto)));
        }

    }
    #endregion

}
