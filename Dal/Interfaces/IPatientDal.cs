using Dal.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dal.Interfaces
{
    public interface IPatientDal
    {
        Task<List<Patient>> GetAllAsync();
        Task<Patient> GetByIdAsync(int id);
        Task<Patient> GetByIdentityNumberAsync(string identityNumber);
        //Task<Patient> GetByUserIdAsync(int userId);
        Task<Patient> AddAsync(Patient patient);
        Task<bool> UpdateAsync(Patient patient);
        Task<bool> DeleteAsync(int id);
        Task<int> GetAppointmentsCountLazyAsync(int patientId);
    }
}
