using MediatR;
using Interfaces;
using Entities.Models.ClassTimetable;
using Application.Modules.ClassTimetable.Queries;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class GetAllClassTimetablesHandler(IClassTimetable context, IFieldPermission fieldPermission) : IRequestHandler<GetAllClassTimetablesQuery, IEnumerable<ClassTimetableModel>>
    {
        private readonly IClassTimetable _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ClassTimetableModel>> Handle(GetAllClassTimetablesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllClassTimetable()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ClassTimetable");
            return items;
        }
    }
}
