using MediatR;
using Interfaces;
using Application.Modules.ExamRegistration.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class GetExamRegistrationHandler(IExamRegistration context) : IRequestHandler<GetExamRegistrationQuery, Response>
    {
        private readonly IExamRegistration _context = context;

        public async Task<Response> Handle(GetExamRegistrationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamRegistration(request.Request);
            return result;
        }
    }
}
