using Dal.Models;

namespace Dal.Interfaces
{
    public interface IDoctorDal
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor?> GetByIdAsync(int id);
        Task<List<Doctor>> GetAllAsync(int? specialtyId = null);
    }
}