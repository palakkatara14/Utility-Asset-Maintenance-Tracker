using System.Collections.Generic;
using System.Threading.Tasks;
using TechnicianService.DTOs;

namespace TechnicianService.Services

{

    public interface IWorkLogService
    {

        Task<IEnumerable<WorkLogDto>> GetAllAsync();

        Task<WorkLogDto?> GetByIdAsync(int id);

        Task<IEnumerable<WorkLogDto>> GetByAssignmentAsync(int assignmentId);

        Task<WorkLogDto> AddAsync(WorkLogDto workLog);

        Task<WorkLogDto?> UpdateAsync(WorkLogDto workLog);

        Task DeleteAsync(int id);

    }

}