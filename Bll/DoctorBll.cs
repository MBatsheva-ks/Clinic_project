using IBll;
using Bll.Converters;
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
            var doctors = await _doctorDal.GetAllAsync();
            return doctors.ToDtoList();
        }

        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var doctor = await _doctorDal.GetByIdAsync(id);
            return doctor?.ToDto();
        }
        public async Task<List<DoctorDto>> GetAllAsync(int? specialtyId = null)
        {
            var doctors = await _doctorDal.GetAllAsync(specialtyId);
            return doctors.ToDtoList();
        }
    }
}