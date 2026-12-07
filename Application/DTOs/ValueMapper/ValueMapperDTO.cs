using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.ValueMapper
{
    public class ValueMapperDTO
    {
        public List<int>? selectedIds { get; set; }
        public string? sourceTableName { get; set; }
    }
}
