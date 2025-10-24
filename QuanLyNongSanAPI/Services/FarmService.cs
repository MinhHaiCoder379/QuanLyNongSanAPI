using Microsoft.EntityFrameworkCore;
using QuanLyNongSanAPI.Data;
using QuanLyNongSanAPI.Models;
using QuanLyNongSanAPI.Services.Interfaces;

namespace QuanLyNongSanAPI.Services
{
	public class FarmService : IFarmService
	{
		private readonly AppDbContext _context;

		public FarmService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Farm>> GetAllAsync()
		{
			return await _context.Farms.ToListAsync();
		}

		public async Task<Farm?> GetByIdAsync(Guid id)
		{
			return await _context.Farms.FindAsync(id);
		}

		public async Task<Farm> CreateAsync(Farm farm)
		{
			farm.Id = Guid.NewGuid();
			farm.CreatedAt = DateTimeOffset.UtcNow;
			_context.Farms.Add(farm);
			await _context.SaveChangesAsync();
			return farm;
		}

		public async Task<bool> UpdateAsync(Guid id, Farm farm)
		{
			if (id != farm.Id) return false;
			_context.Entry(farm).State = EntityState.Modified;
			try
			{
				await _context.SaveChangesAsync();
				return true;
			}
			catch (DbUpdateConcurrencyException)
			{
				return false;
			}
		}

		public async Task<bool> DeleteAsync(Guid id)
		{
			var f = await _context.Farms.FindAsync(id);
			if (f == null) return false;
			_context.Farms.Remove(f);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
