using MediatR;
using Interfaces;
using Application.Modules.DisciplinaryCase.Queries;
using Entities.Models.Response;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class GetDisciplinaryCaseListProfileHandler(IDisciplinaryCase context) : IRequestHandler<GetDisciplinaryCaseListProfileQuery, Response>
    {
        private readonly IDisciplinaryCase _context = context;

        public async Task<Response> Handle(GetDisciplinaryCaseListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetDisciplinaryCase_DisciplinaryCaseListProfile(request.Request);
            return result;
        }
    }
}
