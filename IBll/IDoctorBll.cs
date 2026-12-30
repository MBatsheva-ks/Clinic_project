using Dto;

namespace IBll
{
    public interface IDoctorBll
    {
        Task<List<DoctorDto>> GetAllAsync();
        Task<DoctorDto?> GetByIdAsync(int id);
    }
}