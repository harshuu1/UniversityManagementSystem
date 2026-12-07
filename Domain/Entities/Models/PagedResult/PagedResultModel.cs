namespace Entities.Models.PagedResult
{
    public class PagedResultModel<T>
    {
        /// <summary> The Data the created entity.</summary>
        public IEnumerable<T>? Data { get; set; }

        /// <summary> The TotalCount of the created entity.</summary>
        public int TotalCount { get; set; }
    }
}
