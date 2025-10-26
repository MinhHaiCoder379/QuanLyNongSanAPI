using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
    [Table("AuditLog")]
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? TableName { get; set; }
        public string? Operation { get; set; }
        public string? RecordId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? PerformedBy { get; set; }

        public DateTimeOffset PerformedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
