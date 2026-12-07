using MediatR;
using Interfaces;
using DTOs.ExamRegistration;
using Application.Modules.ExamRegistration.Queries;
using Entities.Models.ExamRegistration;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class GetExamRegistrationByIdHandler(IExamRegistration context, IFieldPermission fieldPermission) : IRequestHandler<GetExamRegistrationByIdQuery, ExamRegistrationModel?>
    {
        private readonly IExamRegistration _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ExamRegistrationModel?> Handle(GetExamRegistrationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetExamRegistrationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ExamRegistration");
            return item;
        }
    }
}
