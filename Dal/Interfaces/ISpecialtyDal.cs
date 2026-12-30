using Dal.Models;

namespace Dal.Interfaces
{
    public interface ISpecialtyDal
    {
        Task<List<Specialty>> GetAllAsync();
        Task<Specialty?> GetByIdAsync(int id);
        Task<Specialty> AddAsync(Specialty specialty);
        Task<bool> UpdateAsync(Specialty specialty);
        Task<bool> DeleteAsync(int id);
    }
}