using MediatR;
using Interfaces;
using Application.Modules.GradeScaleConfig.Queries;
using Entities.Models.Response;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class GetGradeScaleConfigListProfileHandler(IGradeScaleConfig context) : IRequestHandler<GetGradeScaleConfigListProfileQuery, Response>
    {
        private readonly IGradeScaleConfig _context = context;

        public async Task<Response> Handle(GetGradeScaleConfigListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetGradeScaleConfig_GradeScaleConfigListProfile(request.Request);
            return result;
        }
    }
}
