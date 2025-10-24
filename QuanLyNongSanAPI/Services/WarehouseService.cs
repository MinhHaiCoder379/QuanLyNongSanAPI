using Microsoft.EntityFrameworkCore;
using QuanLyNongSanAPI.Data;
using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services
{
	public class WarehouseService
	{
		private readonly AppDbContext _context;

		public WarehouseService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Warehouse>> GetAllAsync()
		{
			return await _context.Warehouses.ToListAsync();
		}

		public async Task<Warehouse?> GetByIdAsync(int id)
		{
			return await _context.Warehouses.FindAsync(id);
		}

		public async Task<Warehouse> CreateAsync(Warehouse warehouse)
		{
			_context.Warehouses.Add(warehouse);
			await _context.SaveChangesAsync();
			return warehouse;
		}

		public async Task UpdateAsync(Warehouse warehouse)
		{
			_context.Entry(warehouse).State = EntityState.Modified;
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var warehouse = await _context.Warehouses.FindAsync(id);
			if (warehouse != null)
			{
				_context.Warehouses.Remove(warehouse);
				await _context.SaveChangesAsync();
			}
		}
	}
}
