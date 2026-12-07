using MediatR;
using Interfaces;
using Entities.Models.AlumniProfile;
using Application.Modules.AlumniProfile.Queries;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class GetAllAlumniProfilesHandler(IAlumniProfile context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAlumniProfilesQuery, IEnumerable<AlumniProfileModel>>
    {
        private readonly IAlumniProfile _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AlumniProfileModel>> Handle(GetAllAlumniProfilesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAlumniProfile()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AlumniProfile");
            return items;
        }
    }
}
