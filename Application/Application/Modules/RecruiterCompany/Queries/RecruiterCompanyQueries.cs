using DTOs.RecruiterCompany;
using Entities.Models.RecruiterCompany;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.RecruiterCompany.Queries
{
     public sealed record GetAllRecruiterCompanysQuery() : IRequest<IEnumerable<RecruiterCompanyModel>>;
     public sealed record GetRecruiterCompanyByIdQuery(Int32 Id) : IRequest<RecruiterCompanyModel?>;
     public sealed record GetRecruiterCompanyQuery(Request Request) : IRequest<Response>;
     public sealed record GetRecruiterCompanyListProfileQuery(Request Request) : IRequest<Response>;
}
