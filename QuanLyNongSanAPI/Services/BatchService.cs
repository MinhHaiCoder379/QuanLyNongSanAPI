using Microsoft.EntityFrameworkCore;
using QuanLyNongSanAPI.Data;
using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services
{
	public class BatchService
	{
		private readonly AppDbContext _context;

		public BatchService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Batch>> GetAllAsync()
		{
			return await _context.Batches
				.Include(b => b.Farm)
				.Include(b => b.Product)
				.ToListAsync();
		}

		public async Task<Batch?> GetByIdAsync(Guid id)
		{
			return await _context.Batches
				.Include(b => b.Farm)
				.Include(b => b.Product)
				.FirstOrDefaultAsync(b => b.Id == id);
		}

		public async Task<Batch> CreateAsync(Batch batch)
		{
			batch.Id = Guid.NewGuid();
			batch.CreatedAt = DateTimeOffset.UtcNow;
			_context.Batches.Add(batch);
			await _context.SaveChangesAsync();
			return batch;
		}

		public async Task UpdateAsync(Batch batch)
		{
			_context.Entry(batch).State = EntityState.Modified;
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(Guid id)
		{
			var batch = await _context.Batches.FindAsync(id);
			if (batch != null)
			{
				_context.Batches.Remove(batch);
				await _context.SaveChangesAsync();
			}
		}
	}
}
