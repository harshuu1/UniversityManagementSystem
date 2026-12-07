using MediatR;
using Interfaces;
using Application.Modules.GradeScaleConfig.Queries;
using Entities.Models.Response;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class GetGradeScaleConfigHandler(IGradeScaleConfig context) : IRequestHandler<GetGradeScaleConfigQuery, Response>
    {
        private readonly IGradeScaleConfig _context = context;

        public async Task<Response> Handle(GetGradeScaleConfigQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetGradeScaleConfig(request.Request);
            return result;
        }
    }
}
