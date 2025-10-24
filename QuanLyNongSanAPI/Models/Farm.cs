using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNongSanAPI.Models
{
	[Table("Farms")]
    // test push to github

    public class Farm
	{
		[Key]
		public Guid Id { get; set; }

		[Required, MaxLength(50)]
		public string Code { get; set; } = string.Empty;

		[Required, MaxLength(200)]
		public string Name { get; set; } = string.Empty;

		public Guid? OwnerUserId { get; set; }  // FK tới Users

		[MaxLength(500)]
		public string? Location { get; set; }

		[MaxLength(200)]
		public string? Contact { get; set; }

		public DateTimeOffset CreatedAt { get; set; }

		// Quan hệ 1-nhiều: 1 Farm có nhiều Batch
		public ICollection<Batch>? Batches { get; set; }
	}
}
