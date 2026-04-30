using System;

namespace Attendance.API.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public Guid TenantId { get; set; }
        public int EntryUserId { get; set; } = 1;
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;
        public int? UpdateUserId { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}

