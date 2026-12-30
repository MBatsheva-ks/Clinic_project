using IBll;
using Dal.Interfaces;
using Dto;
using Bll.Converters;

namespace Bll
{
    public class SpecialtyBll : ISpecialtyBll
    {
        private readonly ISpecialtyDal _specialtyDal;

        public SpecialtyBll(ISpecialtyDal specialtyDal)
        {
            _specialtyDal = specialtyDal;
        }

        public async Task<List<SpecialtyDto>> GetAllAsync()
        {
            var specialties = await _specialtyDal.GetAllAsync();
            return specialties.ToDtoList();
        }

        public async Task<SpecialtyDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;
            var specialty = await _specialtyDal.GetByIdAsync(id);
            return specialty?.ToDto();
        }

        public async Task<SpecialtyDto> AddAsync(SpecialtyDto specialty)
        {
            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                throw new ArgumentException("שם התמחות הוא שדה חובה.");

            specialty.SpecialtyName = specialty.SpecialtyName.Trim();
            specialty.Description = specialty.Description?.Trim();

            var newSpecialty = await _specialtyDal.AddAsync(specialty.ToEntity());
            return newSpecialty.ToDto();
        }

        public async Task<bool> UpdateAsync(SpecialtyDto specialty)
        {
            if (specialty.SpecialtyId <= 0)
                throw new ArgumentException("מזהה התמחות לא תקין.");

            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                throw new ArgumentException("שם התמחות הוא שדה חובה.");

            specialty.SpecialtyName = specialty.SpecialtyName.Trim();
            specialty.Description = specialty.Description?.Trim();

            return await _specialtyDal.UpdateAsync(specialty.ToEntity());
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;
            return await _specialtyDal.DeleteAsync(id);
        }
    }
}