using DTOs.ResourceString;
using Entities.Models.Request;
using Entities.Models.ResourceString;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ResourceString.Queries
{
    public class ResourceStringQueries
    {
        //Get All Data ResourceString
        public sealed record GetAllResourceStringsQuery() : IRequest<IEnumerable<ResourceStringModel>>;

        //Get ResourceString By Id
        public sealed record GetResourceStringByIdQuery(int Id) : IRequest<ResourceStringDto>;

        //Get All ResourceString (Server Side Pagination) 
        public sealed record GetAllFieldQuery(Request Request, int languageId = 0) : IRequest<Response>;

        //Get Types Dropdown
        public sealed record GetResourceTypeDropdownQuery() : IRequest<IEnumerable<ResourceTypeModel>>;

        //Get Language Dropdown
        public sealed record GetLanguageDropdownQuery() : IRequest<IEnumerable<Language>>;

    }
}
