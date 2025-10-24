using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services.Interfaces
{
	public interface IFarmService
	{
		Task<List<Farm>> GetAllAsync();
		Task<Farm?> GetByIdAsync(Guid id);
		Task<Farm> CreateAsync(Farm farm);
		Task<bool> UpdateAsync(Guid id, Farm farm);
		Task<bool> DeleteAsync(Guid id);
	}
}
