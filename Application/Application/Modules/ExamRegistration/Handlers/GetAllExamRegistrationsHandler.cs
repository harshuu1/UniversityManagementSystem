using MediatR;
using Interfaces;
using Entities.Models.ExamRegistration;
using Application.Modules.ExamRegistration.Queries;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class GetAllExamRegistrationsHandler(IExamRegistration context, IFieldPermission fieldPermission) : IRequestHandler<GetAllExamRegistrationsQuery, IEnumerable<ExamRegistrationModel>>
    {
        private readonly IExamRegistration _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ExamRegistrationModel>> Handle(GetAllExamRegistrationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllExamRegistration()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ExamRegistration");
            return items;
        }
    }
}
