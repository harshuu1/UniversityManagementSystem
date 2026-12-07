using System.Collections;

namespace Entities.Models.Response
{
    public class Response
    {
        public Response(IList data, Dictionary<string, Dictionary<string, string>>? aggregates = null,int total = 0,bool isGrouped = false)
        {
            if (isGrouped)
            {
                Groups = data;
            }
            else
            {
                Data = data;
            }

            Total = total;
            Aggregates = aggregates ?? [];
        }
        public IList Data { get; set; } = default!;
        private IList Groups { get; set; } = default!;
        private Dictionary<string, Dictionary<string, string>> Aggregates { get; set; } = default!;
        public int Total { get; set; }

        public object ToResult()
        {
            return new
            {
                Data,
                Groups,
                Total,
                Aggregates
            };
        }
    }

}
