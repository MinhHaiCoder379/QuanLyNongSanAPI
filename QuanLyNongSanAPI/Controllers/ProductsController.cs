using Microsoft.AspNetCore.Mvc;
using QuanLyNongSanAPI.Models;
using QuanLyNongSanAPI.Services;

namespace QuanLyNongSanAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductsController : ControllerBase
	{
		private readonly ProductService _service;

		public ProductsController(ProductService service)
		{
			_service = service;
		}

		// GET: api/products
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
		{
			var products = await _service.GetAllAsync();
			return Ok(products);
		}

		// GET: api/products/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Product>> GetProduct(Guid id)
		{
			var product = await _service.GetByIdAsync(id);
			if (product == null)
				return NotFound();

			return Ok(product);
		}

		// POST: api/products
		[HttpPost]
		public async Task<ActionResult<Product>> CreateProduct(Product product)
		{
			var created = await _service.CreateAsync(product);
			return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
		}

		// PUT: api/products/{id}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateProduct(Guid id, Product product)
		{
			if (id != product.Id)
				return BadRequest();

			await _service.UpdateAsync(product);
			return NoContent();
		}

		// DELETE: api/products/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProduct(Guid id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}
	}
}
