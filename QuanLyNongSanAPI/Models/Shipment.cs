using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
	[Table("Shipments")]
	public class Shipment
	{
		[Key]
		public Guid Id { get; set; }

		[Required, MaxLength(100)]
		public string ShipmentCode { get; set; } = string.Empty;

		public Guid? FromWarehouseId { get; set; }
		public Guid? ToWarehouseId { get; set; }
		public Guid? ToRetailerId { get; set; }

		[MaxLength(200)]
		public string? Carrier { get; set; }

		public DateTimeOffset? DepartureAt { get; set; }
		public DateTimeOffset? EstimatedArrivalAt { get; set; }

		[Required, MaxLength(50)]
		public string Status { get; set; } = "Created";

		public DateTimeOffset CreatedAt { get; set; }
	}
}
