using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services.Interfaces
{
    public interface IDistributorService
    {
        Task<IEnumerable<Distributor>> GetAllAsync();
        Task<Distributor?> GetByIdAsync(Guid id);
        Task<Distributor> CreateAsync(Distributor d);
        Task UpdateAsync(Distributor d);
        Task DeleteAsync(Guid id);
    }
}
