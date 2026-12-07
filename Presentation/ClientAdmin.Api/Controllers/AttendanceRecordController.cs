using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Services;
using Entities.Models.AttendanceRecord;
using BusinessRule.AttendanceRecord;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AttendanceRecord.Queries;
using Application.Modules.AttendanceRecord.Commands;
using DTOs.AttendanceRecord;
using DTOs.AttendanceRecord.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AttendanceRecord operations
    /// </summary>
    [Route("attendancerecords")]
    [ApiController]
    public class AttendanceRecordController(IAttendanceRecord context, AttendanceRecordRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAttendanceRecord _context = context;
        private readonly AttendanceRecordRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AttendanceRecord records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAttendanceRecordsQuery()));
        }

        /// <summary>
        /// Gets AttendanceRecord by ID
        /// </summary>
        /// <param name="id">The ID of the AttendanceRecord to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttendanceRecordById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAttendanceRecordByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific attendancerecord by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAttendanceRecordReferences(Int32 id)
        {
          var references = (await _context.GetAttendanceRecordReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AttendanceRecord data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAttendanceRecord([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAttendanceRecordQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AttendanceRecordListProfile data
        /// </summary>
        [HttpPost("attendancerecordlistprofile")]
        public async Task<IActionResult> GetAttendanceRecordListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAttendanceRecordListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AttendanceRecord
        /// </summary>
        [HttpPost("/attendancerecord")]
        public async Task<IActionResult> CreateAttendanceRecord([FromBody] AttendanceRecordModel attendancerecord)
        {
            return Ok(await _mediator.Send(new CreateAttendanceRecordCommand(attendancerecord)));
        }

        /// <summary>
        /// Updates a AttendanceRecord
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAttendanceRecord([FromBody] AttendanceRecordModel attendancerecord)
        {
            return Ok(await _mediator.Send(new UpdateAttendanceRecordCommand(attendancerecord)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AttendanceRecord by ID
        /// </summary>
        /// <param name="id">AttendanceRecord ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAttendanceRecordCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AttendanceRecord for AttendanceRecordForm form
        /// </summary>
        [HttpPost("/forms/attendancerecordform")]
        public async Task<CreationResponseModel<Int32>> CreateAttendanceRecordForm([FromBody] AttendanceRecordCardViewProfileDTO attendancerecord)
        {

            return await _mediator.Send(new CreateAttendanceRecordFormCommand(attendancerecord));
        }

        /// <summary>
        /// Updates AttendanceRecord for AttendanceRecordForm form
        /// </summary>
        [HttpPut("/forms/attendancerecordform")]
        public async Task<CreationResponseModel<Int32>> UpdateAttendanceRecordForm([FromBody] AttendanceRecordCardViewProfileDTO attendancerecord)
        {

            return await _mediator.Send(new UpdateAttendanceRecordFormCommand(attendancerecord));
        }

        #endregion


    }
}
