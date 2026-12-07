using MediatR;
using Interfaces;
using DTOs.ClassTimetable;
using Application.Modules.ClassTimetable.Queries;
using Entities.Models.ClassTimetable;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class GetClassTimetableByIdHandler(IClassTimetable context, IFieldPermission fieldPermission) : IRequestHandler<GetClassTimetableByIdQuery, ClassTimetableModel?>
    {
        private readonly IClassTimetable _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ClassTimetableModel?> Handle(GetClassTimetableByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetClassTimetableById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ClassTimetable");
            return item;
        }
    }
}
