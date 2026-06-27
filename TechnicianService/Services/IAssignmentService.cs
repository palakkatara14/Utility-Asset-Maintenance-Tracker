using System.Collections.Generic;
using System.Threading.Tasks;
using TechnicianService.DTOs;

namespace TechnicianService.Services

{

    public interface IAssignmentService
    {

        Task<IEnumerable<AssignmentDto>> GetAllAsync();

        Task<AssignmentDto?> GetByIdAsync(int id);

        Task<IEnumerable<AssignmentDto>> GetByTechnicianAsync(int technicianId);

        Task<AssignmentDto> AddAsync(AssignmentDto assignment);

        Task DeleteAsync(int id);

    }

}