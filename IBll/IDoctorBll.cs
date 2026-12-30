using Dto;

namespace IBll
{
    public interface IDoctorBll
    {
        Task<List<DoctorDto>> GetAllAsync(int? specialtyId = null);
        Task<DoctorDto?> GetByIdAsync(int id);
    }
}