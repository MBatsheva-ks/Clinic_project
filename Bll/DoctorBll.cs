using Bll.Interfaces;
using Dal.Interfaces;
using Dto;

namespace Bll
{
    public class DoctorBll : IDoctorBll
    {
        private readonly IDoctorDal _doctorDal;

        public DoctorBll(IDoctorDal doctorDal)
        {
            _doctorDal = doctorDal;
        }

        public async Task<List<DoctorDto>> GetAllAsync()
        {
            return await _doctorDal.GetAllAsync();
        }

        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;
            return await _doctorDal.GetByIdAsync(id);
        }
    }
}