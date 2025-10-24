using Microsoft.EntityFrameworkCore;
using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Product> Products { get; set; }
		public DbSet<Farm> Farms { get; set; }
		public DbSet<Batch> Batches { get; set; }
		public DbSet<Warehouse> Warehouses { get; set; }
		public DbSet<Shipment> Shipments { get; set; }
		public DbSet<ShipmentItem> ShipmentItems { get; set; }
	}
}
