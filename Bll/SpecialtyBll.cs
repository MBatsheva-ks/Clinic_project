using Bll.Interfaces;
using Dal.Interfaces;
using Dto;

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
            return await _specialtyDal.GetAllAsync();
        }

        public async Task<SpecialtyDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;
            return await _specialtyDal.GetByIdAsync(id);
        }

        public async Task<SpecialtyDto> AddAsync(SpecialtyDto specialty)
        {
            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                throw new ArgumentException("שם התמחות הוא שדה חובה.");

            specialty.SpecialtyName = specialty.SpecialtyName.Trim();
            specialty.Description = specialty.Description?.Trim();

            return await _specialtyDal.AddAsync(specialty);
        }

        public async Task<bool> UpdateAsync(SpecialtyDto specialty)
        {
            if (specialty.SpecialtyId <= 0)
                throw new ArgumentException("מזהה התמחות לא תקין.");

            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                throw new ArgumentException("שם התמחות הוא שדה חובה.");

            specialty.SpecialtyName = specialty.SpecialtyName.Trim();
            specialty.Description = specialty.Description?.Trim();

            return await _specialtyDal.UpdateAsync(specialty);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;
            return await _specialtyDal.DeleteAsync(id);
        }
    }
}