using MediatR;
using Interfaces;
using DTOs.GradeScaleConfig;
using Application.Modules.GradeScaleConfig.Queries;
using Entities.Models.GradeScaleConfig;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class GetGradeScaleConfigByIdHandler(IGradeScaleConfig context, IFieldPermission fieldPermission) : IRequestHandler<GetGradeScaleConfigByIdQuery, GradeScaleConfigModel?>
    {
        private readonly IGradeScaleConfig _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<GradeScaleConfigModel?> Handle(GetGradeScaleConfigByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetGradeScaleConfigById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "GradeScaleConfig");
            return item;
        }
    }
}
