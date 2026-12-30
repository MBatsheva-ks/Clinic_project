using Dal.Interfaces;
using Dal.Models;
using Microsoft.EntityFrameworkCore;

namespace Dal
{
    public class SpecialtyDal : ISpecialtyDal
    {
        private readonly ClinicDBContext _context;

        public SpecialtyDal(ClinicDBContext context)
        {
            _context = context;
        }

        public async Task<List<Specialty>> GetAllAsync()
        {
            var list = await _context.Specialties.ToListAsync();
            return list;
        }

        public async Task<Specialty?> GetByIdAsync(int id)
        {
            var entity = await _context.Specialties.FindAsync(id);
            return entity;
        }

        public async Task<Specialty> AddAsync(Specialty specialty)
        {
            _context.Specialties.Add(specialty);
            await _context.SaveChangesAsync();
            return specialty;
        }

        public async Task<bool> UpdateAsync(Specialty specialty)
        {
            var existing = await _context.Specialties.FindAsync(specialty.SpecialtyId);
            if (existing == null) return false;

            existing.SpecialtyName = specialty.SpecialtyName;
            existing.Description = specialty.Description;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Specialties.FindAsync(id);
            if (existing == null) return false;

            _context.Specialties.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}