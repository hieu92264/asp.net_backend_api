namespace MiddleAspNet.Core.Entities
{
    public abstract class BaseEntity
    {
        public long Id { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
