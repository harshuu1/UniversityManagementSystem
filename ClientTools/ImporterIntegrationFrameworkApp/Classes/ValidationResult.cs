using Entities.Models.RuleCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImporterIntegrationFrameworkApp.Classes
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<ValidationModel> Errors { get; set; } = new List<ValidationModel>();
    }

    public class RejectionRecord
    {
        public int RecordNumber { get; set; }
        public string TableName { get; set; }
        public string RecordType { get; set; } // "Header" or "Detail"
        public int? DetailItemNumber { get; set; }
        public string OriginalData { get; set; }
        public List<ValidationModel> ValidationErrors { get; set; } = new List<ValidationModel>();
        public DateTime RejectedDate { get; set; }
        public int? ParentRecordNumber { get; set; }
        public int? ParentId { get; set; }
    }
}
