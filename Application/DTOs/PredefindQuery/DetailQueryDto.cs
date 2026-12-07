
using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace DTOs.PredefindQuery;

public class DetailQueryDto
{

    /// <summary>
    /// Unique identifier for the predefined query.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Display name of the predefined query.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Save the parent query id if this query is a detail query, otherwise null.
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// Save the list of detail query ids associated with this parameter, if any.
    /// </summary>
    public List<int>? DetailQueryIds { get; set; }


    /// <summary>0 = NotSet, 1 = Header, 2 = Detail</summary>
    public QueryRoleEnum QueryRole { get; set; }

}
