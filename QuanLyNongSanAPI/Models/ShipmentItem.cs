using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
	[Table("ShipmentItems")]
	public class ShipmentItem
	{
		[Key]
		public Guid Id { get; set; }

		public Guid ShipmentId { get; set; }
		public Guid BatchId { get; set; }

		[Column(TypeName = "decimal(18,3)")]
		public decimal Quantity { get; set; }
	}
}
