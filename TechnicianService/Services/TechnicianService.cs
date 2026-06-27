using TechnicianService.Data;
using TechnicianService.DTOs;
using TechnicianService.Models;
using Microsoft.EntityFrameworkCore;

namespace TechnicianService.Services
{
    public class TechnicianService : ITechnicianService
    {
        private readonly TechnicianDbContext _context;
        public TechnicianService(TechnicianDbContext context) => _context = context;

        public async Task<IEnumerable<TechnicianDto>> GetAllAsync()
            => await _context.Technicians
                // select : convert database data to dto 
                //copy values from databse to dto
                .Select(t => new TechnicianDto { TechnicianID = t.TechnicianID, Name = t.Name, SkillSet = t.SkillSet })
                .ToListAsync();

        public async Task<TechnicianDto> GetByIdAsync(int id)
        {
            var tech = await _context.Technicians.FindAsync(id);
            return tech == null ? null : new TechnicianDto { TechnicianID = tech.TechnicianID, Name = tech.Name, SkillSet = tech.SkillSet };
        }

        public async Task<TechnicianDto> AddAsync(TechnicianDto dto)
        {
            var tech = new Technician { Name = dto.Name, SkillSet = dto.SkillSet };
            _context.Technicians.Add(tech);
            //save changes to database
            await _context.SaveChangesAsync();
            //after saving to database ,a new technician id is generated
            //and assigned is back to technician dto
            dto.TechnicianID = tech.TechnicianID;
            return dto; //return dto means json format
        }

        public async Task<TechnicianDto> UpdateAsync(TechnicianDto dto)
        {
            var tech = await _context.Technicians.FindAsync(dto.TechnicianID);
            if (tech == null) return null;
            //updates values
            tech.Name = dto.Name;
            tech.SkillSet = dto.SkillSet;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task DeleteAsync(int id)
        {
            var tech = await _context.Technicians.FindAsync(id);
            if (tech != null)
            {
                _context.Technicians.Remove(tech);
                await _context.SaveChangesAsync();
            }
        }
    }
}
