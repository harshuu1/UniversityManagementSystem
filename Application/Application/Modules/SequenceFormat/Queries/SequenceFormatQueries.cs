using DTOs.SequenceFormat;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SequenceFormat;
using MediatR;

namespace Application.Modules.SequenceFormat.Queries
{
    public class SequenceFormatQueries
    {
        // Get All SequenceFormat
        public sealed record GetAllSequenceFormatsQuery() : IRequest<IEnumerable<SequenceFormatModel>>;
        // Get SequenceFormat By Id
        public sealed record GetSequenceFormatByIdQuery(int Id) : IRequest<SequenceFormatDTO?>;
        // Get All SequenceFormat (Server Side Pagination) 
        public sealed record GetSequenceFormatsByRequestQuery(Request Request) : IRequest<Response>;
    }
}

