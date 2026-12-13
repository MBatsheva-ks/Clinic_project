using Dal.Converters;
using Dal.Interfaces;
using Dal.Models;
using Dto;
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

        public async Task<List<SpecialtyDto>> GetAllAsync()
        {
            var list = await _context.Specialties.ToListAsync();
            return list.ToDtoList();
        }

        public async Task<SpecialtyDto?> GetByIdAsync(int id)
        {
            var entity = await _context.Specialties.FindAsync(id);
            return entity?.ToDto();
        }

        public async Task<SpecialtyDto> AddAsync(SpecialtyDto specialtyDto)
        {
            var entity = specialtyDto.ToEntity();
            _context.Specialties.Add(entity);
            await _context.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task<bool> UpdateAsync(SpecialtyDto specialtyDto)
        {
            var existing = await _context.Specialties.FindAsync(specialtyDto.SpecialtyId);
            if (existing == null) return false;

            existing.SpecialtyName = specialtyDto.SpecialtyName;
            existing.Description = specialtyDto.Description;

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