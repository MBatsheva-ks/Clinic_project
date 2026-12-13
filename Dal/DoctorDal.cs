using Dal.Converters;
using Dal.Interfaces;
using Dal.Models;
using Dto;
using Microsoft.EntityFrameworkCore;

namespace Dal
{
    public class DoctorDal : IDoctorDal
    {
        private readonly ClinicDBContext _context;

        public DoctorDal(ClinicDBContext context)
        {
            _context = context;
        }

        public async Task<List<DoctorDto>> GetAllAsync()
        {
            var doctors = await _context.Doctors
                .Include(d => d.Specialty)
                .ToListAsync();

            return doctors.ToDtoList();
        }

        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.DoctorId == id);

            return doctor?.ToDto();
        }
    }
}