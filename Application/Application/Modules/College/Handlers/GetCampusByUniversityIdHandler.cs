using MediatR;
using Interfaces;
using Entities.Models.Campus;
using Application.Modules.College.Queries;

namespace Application.Modules.College.Handlers
{
    public class GetCampusByUniversityIdHandler(ICollege context) : IRequestHandler<GetCampusByUniversityIdQuery, IEnumerable<CampusModel>>
    {
        private readonly ICollege _context = context;

        public async Task<IEnumerable<CampusModel>> Handle(GetCampusByUniversityIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetCampusByUniversityId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
