using Dto;

namespace Bll.Interfaces
{
    public interface IDoctorBll
    {
        Task<List<DoctorDto>> GetAllAsync();
        Task<DoctorDto?> GetByIdAsync(int id);
    }
}