using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
	[Table("Batches")]
	public class Batch
	{
		[Key]
		public Guid Id { get; set; }

		[Required, MaxLength(100)]
		public string BatchCode { get; set; } = string.Empty;

		public Guid ProductId { get; set; }

		public Guid FarmId { get; set; }

		public DateTime? HarvestDate { get; set; }

		[Column(TypeName = "decimal(18,3)")]
		public decimal Quantity { get; set; }

		[MaxLength(20)]
		public string? Unit { get; set; } = "kg";

		[MaxLength(200)]
		public string? CertificationRef { get; set; }

		public string? OriginData { get; set; }

		public DateTimeOffset CreatedAt { get; set; }

		public Farm? Farm { get; set; }
		public Product? Product { get; set; }
	}
}
