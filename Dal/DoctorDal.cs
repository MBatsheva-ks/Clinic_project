using Dal.Interfaces;
using Dal.Models;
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

        public async Task<List<Doctor>> GetAllAsync()
        {
            var doctors = await _context.Doctors
                .Include(d => d.Specialty)
                .ToListAsync();

            return doctors;
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.DoctorId == id);

            return doctor;
        }
        public async Task<List<Doctor>> GetAllAsync(int? specialtyId = null)
        {
            return await _context.Doctors
                .Include(d => d.Specialty)
                .Where(d => d.IsActive && (specialtyId == null || d.SpecialtyId == specialtyId))
                .ToListAsync();
        }
    }
}