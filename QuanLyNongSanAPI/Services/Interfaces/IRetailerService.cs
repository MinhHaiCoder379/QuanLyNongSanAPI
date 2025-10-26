using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services.Interfaces
{
    public interface IRetailerService
    {
        Task<IEnumerable<Retailer>> GetAllAsync();
        Task<Retailer?> GetByIdAsync(Guid id);
        Task<Retailer> CreateAsync(Retailer r);
        Task UpdateAsync(Retailer r);
        Task DeleteAsync(Guid id);
    }
}
