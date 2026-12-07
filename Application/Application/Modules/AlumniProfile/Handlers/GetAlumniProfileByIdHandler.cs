using MediatR;
using Interfaces;
using DTOs.AlumniProfile;
using Application.Modules.AlumniProfile.Queries;
using Entities.Models.AlumniProfile;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class GetAlumniProfileByIdHandler(IAlumniProfile context, IFieldPermission fieldPermission) : IRequestHandler<GetAlumniProfileByIdQuery, AlumniProfileModel?>
    {
        private readonly IAlumniProfile _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AlumniProfileModel?> Handle(GetAlumniProfileByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAlumniProfileById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AlumniProfile");
            return item;
        }
    }
}
