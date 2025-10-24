using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
	[Table("Warehouses")]
	public class Warehouse
	{
		[Key]
		public Guid Id { get; set; }

		[MaxLength(50)]
		public string? Code { get; set; }

		[MaxLength(200)]
		public string? Name { get; set; }

		[MaxLength(500)]
		public string? Location { get; set; }

		[Column(TypeName = "decimal(18,3)")]
		public decimal? Capacity { get; set; }

		public DateTimeOffset CreatedAt { get; set; }

		public ICollection<Shipment>? Shipments { get; set; }
	}
}
