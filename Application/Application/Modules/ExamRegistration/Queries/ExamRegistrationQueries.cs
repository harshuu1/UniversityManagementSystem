using Entities.Models.RoomVenue;
using DTOs.ExamRegistration;
using Entities.Models.ExamRegistration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ExamRegistration.Queries
{
     public sealed record GetAllExamRegistrationsQuery() : IRequest<IEnumerable<ExamRegistrationModel>>;
     public sealed record GetExamRegistrationByIdQuery(Int32 Id) : IRequest<ExamRegistrationModel?>;
     public sealed record GetExamRegistrationQuery(Request Request) : IRequest<Response>;
     public sealed record GetRoomVenueByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<RoomVenueModel>>;
     public sealed record GetExamRegistrationListProfileQuery(Request Request) : IRequest<Response>;
}
