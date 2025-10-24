using Microsoft.AspNetCore.Mvc;
using QuanLyNongSanAPI.Models;
using QuanLyNongSanAPI.Services;

namespace QuanLyNongSanAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BatchesController : ControllerBase
	{
		private readonly BatchService _service;

		public BatchesController(BatchService service)
		{
			_service = service;
		}

		// GET: api/batches
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Batch>>> GetBatches()
		{
			var batches = await _service.GetAllAsync();
			return Ok(batches);
		}

		// GET: api/batches/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Batch>> GetBatch(Guid id)
		{
			var batch = await _service.GetByIdAsync(id);
			if (batch == null)
				return NotFound();

			return Ok(batch);
		}

		// POST: api/batches
		[HttpPost]
		public async Task<ActionResult<Batch>> CreateBatch(Batch batch)
		{
			var created = await _service.CreateAsync(batch);
			return CreatedAtAction(nameof(GetBatch), new { id = created.Id }, created);
		}

		// PUT: api/batches/{id}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateBatch(Guid id, Batch batch)
		{
			if (id != batch.Id)
				return BadRequest();

			await _service.UpdateAsync(batch);
			return NoContent();
		}

		// DELETE: api/batches/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteBatch(Guid id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}
	}
}
