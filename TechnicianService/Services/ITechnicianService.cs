using TechnicianService.DTOs;

namespace TechnicianService.Services
{
    public interface ITechnicianService
    {
        Task<IEnumerable<TechnicianDto>> GetAllAsync();
        Task<TechnicianDto> GetByIdAsync(int id);
        Task<TechnicianDto> AddAsync(TechnicianDto technician);
        Task<TechnicianDto> UpdateAsync(TechnicianDto technician);
        Task DeleteAsync(int id);
    }
}
