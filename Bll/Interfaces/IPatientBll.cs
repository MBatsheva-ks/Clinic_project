using Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bll.Interfaces
{
    public interface IPatientBll
    {
        Task<List<PatientDto>> GetAllPatientsAsync();
        Task<PatientDto> GetPatientByIdAsync(int id);
        Task<PatientDto> GetPatientByIdentityNumberAsync(string identityNumber);
        //Task<PatientDto> GetPatientByUserIdAsync(int userId);
        Task<PatientDto> AddPatientAsync(PatientDto patientDto);
        Task<bool> UpdatePatientAsync(PatientDto patientDto);
        Task<bool> DeletePatientAsync(int id);
    }
}
