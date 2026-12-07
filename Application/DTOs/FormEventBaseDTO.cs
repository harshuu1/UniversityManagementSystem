using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public abstract class FormEventBaseDTO
    {
        public int? FormEventId { get; set; }
        public string? FormEventName { get; set; }
        public string? ChangeReason { get; set; }
    }
}
