
using Microsoft.EntityFrameworkCore;
using TechnicianService.Data;
using TechnicianService.DTOs;
using TechnicianService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechnicianService.Services

{

    public class WorkLogService : IWorkLogService
    {

        private readonly TechnicianDbContext _context;


        public WorkLogService(TechnicianDbContext context) => _context = context;


        public async Task<IEnumerable<WorkLogDto>> GetAllAsync()

        {

            return await _context.WorkLogs

                .Select(w => new WorkLogDto
                {

                    WorkLogID = w.WorkLogID,

                    AssignmentID = w.AssignmentID,

                    StartTime = w.StartTime,

                    EndTime = w.EndTime,

                    Notes = w.Notes

                })

                .ToListAsync();

        }


        public async Task<WorkLogDto?> GetByIdAsync(int id)

        {

            var log = await _context.WorkLogs.FindAsync(id);

            if (log == null) return null;


            return new WorkLogDto
            {

                WorkLogID = log.WorkLogID,

                AssignmentID = log.AssignmentID,

                StartTime = log.StartTime,

                EndTime = log.EndTime,

                Notes = log.Notes

            };

        }


        public async Task<WorkLogDto> AddAsync(WorkLogDto dto)

        {

            var existing = await _context.WorkLogs

                .FirstOrDefaultAsync(w => w.AssignmentID == dto.AssignmentID);


            if (existing != null)

            {

                throw new InvalidOperationException("A WorkLog already exists for this assignment.");

            }


            var log = new WorkLog
            {

                AssignmentID = dto.AssignmentID,

                StartTime = dto.StartTime,

                EndTime = dto.EndTime,

                Notes = dto.Notes

            };


            _context.WorkLogs.Add(log);

            await _context.SaveChangesAsync();
            //assigned it back to worklog dto

            dto.WorkLogID = log.WorkLogID;

            return dto;

        }


        public async Task<WorkLogDto?> UpdateAsync(WorkLogDto dto)

        {

            var log = await _context.WorkLogs.FindAsync(dto.WorkLogID);

            if (log == null) return null;


            log.AssignmentID = dto.AssignmentID;

            log.StartTime = dto.StartTime;

            log.EndTime = dto.EndTime;

            log.Notes = dto.Notes;


            await _context.SaveChangesAsync();

            return dto;

        }


        public async Task<IEnumerable<WorkLogDto>> GetByAssignmentAsync(int assignmentId)

        {

            return await _context.WorkLogs

                .Where(w => w.AssignmentID == assignmentId)

                .Select(w => new WorkLogDto
                {

                    WorkLogID = w.WorkLogID,

                    AssignmentID = w.AssignmentID,

                    StartTime = w.StartTime,

                    EndTime = w.EndTime,

                    Notes = w.Notes

                })

                .ToListAsync();

        }


        public async Task DeleteAsync(int id)

        {

            var log = await _context.WorkLogs.FindAsync(id);

            if (log != null)

            {

                _context.WorkLogs.Remove(log);

                await _context.SaveChangesAsync();

            }

        }

    }

}