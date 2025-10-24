using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
	[Table("Products")]
	public class Product
	{
		[Key]
		public Guid Id { get; set; }

		[MaxLength(100)]
		public string? SKU { get; set; }

		[Required, MaxLength(200)]
		public string Name { get; set; } = string.Empty;

		[MaxLength(100)]
		public string? Category { get; set; }

		[MaxLength(50)]
		public string? Unit { get; set; } = "kg";

		public DateTimeOffset CreatedAt { get; set; }

		public ICollection<Batch>? Batches { get; set; }
	}
}
