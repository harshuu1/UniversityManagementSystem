using MediatR;
using Interfaces;
using Application.Modules.DisciplinaryCase.Queries;
using Entities.Models.Response;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class GetDisciplinaryCaseHandler(IDisciplinaryCase context) : IRequestHandler<GetDisciplinaryCaseQuery, Response>
    {
        private readonly IDisciplinaryCase _context = context;

        public async Task<Response> Handle(GetDisciplinaryCaseQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetDisciplinaryCase(request.Request);
            return result;
        }
    }
}
