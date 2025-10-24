using Microsoft.AspNetCore.Mvc;
using QuanLyNongSanAPI.Models;
using QuanLyNongSanAPI.Services;

namespace QuanLyNongSanAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class FarmsController : ControllerBase
	{
		private readonly FarmService _service;

		public FarmsController(FarmService service)
		{
			_service = service;
		}

		// GET: api/farms
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Farm>>> GetFarms()
		{
			var farms = await _service.GetAllAsync();
			return Ok(farms);
		}

		// GET: api/farms/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Farm>> GetFarm(Guid id)
		{
			var farm = await _service.GetByIdAsync(id);
			if (farm == null)
				return NotFound();

			return Ok(farm);
		}

		// POST: api/farms
		[HttpPost]
		public async Task<ActionResult<Farm>> CreateFarm(Farm farm)
		{
			var created = await _service.CreateAsync(farm);
			return CreatedAtAction(nameof(GetFarm), new { id = created.Id }, created);
		}

		// PUT: api/farms/{id}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateFarm(Guid id, Farm farm)
		{
			if (id != farm.Id)
				return BadRequest();

			await _service.UpdateAsync(id, farm);
			return NoContent();
		}

		// DELETE: api/farms/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteFarm(Guid id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}
	}
}
