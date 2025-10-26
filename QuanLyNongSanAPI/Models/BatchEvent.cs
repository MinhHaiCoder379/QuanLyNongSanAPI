using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
    [Table("BatchEvents")]
    public class BatchEvent
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid BatchId { get; set; }

        [ForeignKey(nameof(BatchId))]
        public Batch? Batch { get; set; }

        [Required, MaxLength(100)]
        public string EventType { get; set; } = string.Empty;

        public string? EventData { get; set; }

        public Guid? ActorId { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public byte[]? Signature { get; set; }
    }
}
