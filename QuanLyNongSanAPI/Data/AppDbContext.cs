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

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Distributor> Distributors { get; set; }
        public DbSet<Retailer> Retailers { get; set; }
        public DbSet<BatchEvent> BatchEvents { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

    }
}
