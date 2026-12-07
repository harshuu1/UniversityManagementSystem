using Entities.Models.AdmissionSession;
using DTOs.AdmissionApplication;
using Entities.Models.AdmissionApplication;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AdmissionApplication.Queries
{
     public sealed record GetAllAdmissionApplicationsQuery() : IRequest<IEnumerable<AdmissionApplicationModel>>;
     public sealed record GetAdmissionApplicationByIdQuery(Int32 Id) : IRequest<AdmissionApplicationModel?>;
     public sealed record GetAdmissionApplicationQuery(Request Request) : IRequest<Response>;
     public sealed record GetAdmissionSessionByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<AdmissionSessionModel>>;
     public sealed record GetAdmissionApplicationListProfileQuery(Request Request) : IRequest<Response>;
}
