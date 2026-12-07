using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AttendanceRecord;
using DTOs.AttendanceRecord;

namespace Interfaces
    {
    public interface IAttendanceRecord
    {
        Task<Response>GetAttendanceRecord(Request request);
        Task<List<AttendanceRecordModel>> GetAllAttendanceRecord();
        Task<AttendanceRecordModel?> GetAttendanceRecordById(Int32 id);
        Task<Response> GetAttendanceRecord_AttendanceRecordListProfile(Request request);
        Task<IEnumerable<AttendanceRecordReferenceResponse>> GetAttendanceRecordReferencesAsync(Int32 attendancerecordId);
        Task<CreationResponseModel<Int32>>CreateAttendanceRecord(AttendanceRecordModel attendancerecord);
        Task<CreationResponseModel<Int32>>UpdateAttendanceRecord(AttendanceRecordModel attendancerecord);
        Task<bool>DeleteAttendanceRecord(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAttendanceRecordForm(AttendanceRecordModel attendancerecord);
        Task<CreationResponseModel<Int32>>UpdateAttendanceRecordForm(AttendanceRecordModel attendancerecord);
    }
}
