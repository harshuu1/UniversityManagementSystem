using System;

namespace Entities.Models.Audit
{
    public class AuditDeltaLogModel
    {
        public long Id { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? ChangeReason { get; set; }
        public int? ChangedByUserId { get; set; }
        public string? ChangedByUserName { get; set; }
        public string? ChangedByEmail { get; set; }
        public string? ChangedByRoleName { get; set; }
        public string? IpAddress { get; set; }
        public DateTime ChangedAtUtc { get; set; }
        public string? RecordHash { get; set; }
    }

    public class AuditFieldDelta
    {
        public string FieldName { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
    }
}
