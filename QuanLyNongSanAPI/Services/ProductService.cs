using Microsoft.EntityFrameworkCore;
using QuanLyNongSanAPI.Data;
using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services
{
	public class ProductService
	{
		private readonly AppDbContext _context;

		public ProductService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Product>> GetAllAsync()
		{
			return await _context.Products.ToListAsync();
		}

		public async Task<Product?> GetByIdAsync(Guid id)
		{
			return await _context.Products.FindAsync(id);
		}

		public async Task<Product> CreateAsync(Product product)
		{
			product.Id = Guid.NewGuid();
			product.CreatedAt = DateTime.Now;
			_context.Products.Add(product);
			await _context.SaveChangesAsync();
			return product;
		}

		public async Task UpdateAsync(Product product)
		{
			_context.Entry(product).State = EntityState.Modified;
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(Guid id)
		{
			var product = await _context.Products.FindAsync(id);
			if (product != null)
			{
				_context.Products.Remove(product);
				await _context.SaveChangesAsync();
			}
		}
	}
}
