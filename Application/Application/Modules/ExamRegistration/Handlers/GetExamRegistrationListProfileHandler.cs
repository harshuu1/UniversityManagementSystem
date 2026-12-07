using MediatR;
using Interfaces;
using Application.Modules.ExamRegistration.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class GetExamRegistrationListProfileHandler(IExamRegistration context) : IRequestHandler<GetExamRegistrationListProfileQuery, Response>
    {
        private readonly IExamRegistration _context = context;

        public async Task<Response> Handle(GetExamRegistrationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamRegistration_ExamRegistrationListProfile(request.Request);
            return result;
        }
    }
}
