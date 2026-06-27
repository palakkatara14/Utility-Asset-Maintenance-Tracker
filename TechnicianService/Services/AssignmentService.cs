using Microsoft.EntityFrameworkCore;
using TechnicianService.Data;
using TechnicianService.DTOs;
using TechnicianService.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechnicianService.Services

{

    public class AssignmentService : IAssignmentService
    {

        private readonly TechnicianDbContext _context;


        public AssignmentService(TechnicianDbContext context) => _context = context;


        public async Task<IEnumerable<AssignmentDto>> GetAllAsync()

        {

            return await _context.Assignments

                .Include(a => a.Technician)

                .Select(a => new AssignmentDto
                {

                    AssignmentID = a.AssignmentID,

                    WorkOrderID = a.WorkOrderID,

                    TechnicianID = a.TechnicianID,

                    Technician = a.Technician == null ? null : new TechnicianDto
                    {

                        TechnicianID = a.Technician.TechnicianID,

                        Name = a.Technician.Name,

                        SkillSet = a.Technician.SkillSet

                    }

                })

                .ToListAsync();

        }


        public async Task<AssignmentDto?> GetByIdAsync(int id)

        {

            var assignment = await _context.Assignments

                .Include(a => a.Technician)

                .FirstOrDefaultAsync(a => a.AssignmentID == id);


            if (assignment == null) return null;


            return new AssignmentDto
            {

                AssignmentID = assignment.AssignmentID,

                WorkOrderID = assignment.WorkOrderID,

                TechnicianID = assignment.TechnicianID,

                Technician = assignment.Technician == null ? null : new TechnicianDto
                {

                    TechnicianID = assignment.Technician.TechnicianID,

                    Name = assignment.Technician.Name,

                    SkillSet = assignment.Technician.SkillSet

                }

            };

        }


        public async Task<AssignmentDto> AddAsync(AssignmentDto dto)

        {

            var assignment = new Assignment
            {

                WorkOrderID = dto.WorkOrderID,

                TechnicianID = dto.TechnicianID

            };


            _context.Assignments.Add(assignment);

            await _context.SaveChangesAsync();


            dto.AssignmentID = assignment.AssignmentID;

            return dto;

        }


        public async Task<IEnumerable<AssignmentDto>> GetByTechnicianAsync(int technicianId)

        {

            return await _context.Assignments

                .Where(a => a.TechnicianID == technicianId)

                .Include(a => a.Technician)

                .Select(a => new AssignmentDto
                {

                    AssignmentID = a.AssignmentID,

                    WorkOrderID = a.WorkOrderID,

                    TechnicianID = a.TechnicianID,

                    Technician = a.Technician == null ? null : new TechnicianDto
                    {

                        TechnicianID = a.Technician.TechnicianID,

                        Name = a.Technician.Name,

                        SkillSet = a.Technician.SkillSet

                    }

                })

                .ToListAsync();

        }


        public async Task DeleteAsync(int id)

        {

            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment != null)

            {

                _context.Assignments.Remove(assignment);

                await _context.SaveChangesAsync();

            }

        }

    }

}