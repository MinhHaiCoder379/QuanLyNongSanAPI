using Microsoft.AspNetCore.Mvc;
using QuanLyNongSanAPI.Models;
using QuanLyNongSanAPI.Services;

namespace QuanLyNongSanAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class WarehousesController : ControllerBase
	{
		private readonly WarehouseService _service;

		public WarehousesController(WarehouseService service)
		{
			_service = service;
		}

		// GET: api/warehouses
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Warehouse>>> GetWarehouses()
		{
			var warehouses = await _service.GetAllAsync();
			return Ok(warehouses);
		}

		// GET: api/warehouses/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Warehouse>> GetWarehouse(int id)
		{
			var warehouse = await _service.GetByIdAsync(id);
			if (warehouse == null)
				return NotFound();

			return Ok(warehouse);
		}

		// POST: api/warehouses
		[HttpPost]
		public async Task<ActionResult<Warehouse>> CreateWarehouse(Warehouse warehouse)
		{
			var created = await _service.CreateAsync(warehouse);
			return CreatedAtAction(nameof(GetWarehouse), new { id = created.Id }, created);
		}

		// PUT: api/warehouses/{id}
		[HttpPut("{id}")]
        public async Task<IActionResult> UpdateWarehouse(Guid id, Warehouse warehouse)

        {
            if (id != warehouse.Id)
				return BadRequest();

			await _service.UpdateAsync(warehouse);
			return NoContent();
		}

		// DELETE: api/warehouses/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteWarehouse(int id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}
	}
}
