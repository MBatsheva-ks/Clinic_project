using Dal.Models;

namespace Dal.Interfaces
{
    public interface IDoctorDal
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor?> GetByIdAsync(int id);
    }
}