using Dto;

namespace Dal.Interfaces
{
    public interface IDoctorDal
    {
        Task<List<DoctorDto>> GetAllAsync();
        Task<DoctorDto?> GetByIdAsync(int id);
    }
}