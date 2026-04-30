
namespace HRM.Domain.Models.Entity.Common
{
    public abstract class Base
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public Guid TenantId { get; set; }

        // Concurrency
        public byte[]? RowVersion { get; set; }

    }
}