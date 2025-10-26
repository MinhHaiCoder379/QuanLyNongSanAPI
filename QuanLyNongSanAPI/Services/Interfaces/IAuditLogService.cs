using QuanLyNongSanAPI.Models;

namespace QuanLyNongSanAPI.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<AuditLog?> GetByIdAsync(Guid id);
    }
}
