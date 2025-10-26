using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services.Interfaces
{
    public interface IBatchEventService
    {
        Task<IEnumerable<BatchEvent>> GetAllAsync();
        Task<BatchEvent?> GetByIdAsync(Guid id);
        Task<BatchEvent> CreateAsync(BatchEvent e);
        Task DeleteAsync(Guid id);
    }
}
