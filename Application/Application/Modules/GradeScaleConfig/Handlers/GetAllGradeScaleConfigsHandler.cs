using MediatR;
using Interfaces;
using Entities.Models.GradeScaleConfig;
using Application.Modules.GradeScaleConfig.Queries;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class GetAllGradeScaleConfigsHandler(IGradeScaleConfig context, IFieldPermission fieldPermission) : IRequestHandler<GetAllGradeScaleConfigsQuery, IEnumerable<GradeScaleConfigModel>>
    {
        private readonly IGradeScaleConfig _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<GradeScaleConfigModel>> Handle(GetAllGradeScaleConfigsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllGradeScaleConfig()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "GradeScaleConfig");
            return items;
        }
    }
}
