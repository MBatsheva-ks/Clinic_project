using Dal.Converters;
using Dal.Interfaces;
using Dto;
using Bll.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using IBll;
using System.Threading.Tasks;

namespace Bll
{
    public class PatientBll : IPatientBll
    {
        private readonly IPatientDal _patientDal;

        public PatientBll(IPatientDal patientDal)
        {
            _patientDal = patientDal;
        }

        public async Task<List<PatientDto>> GetAllPatientsAsync()
        {
            var patients = await _patientDal.GetAllAsync();
            return PatientConverter.ToDtoList(patients);
        }

        public async Task<PatientDto> GetPatientByIdAsync(int id)
        {
            var patient = await _patientDal.GetByIdAsync(id);
            return PatientConverter.ToDto(patient);
        }

        public async Task<PatientDto> GetPatientByIdentityNumberAsync(string identityNumber)
        {
            var patient = await _patientDal.GetByIdentityNumberAsync(identityNumber);
            return PatientConverter.ToDto(patient);
        }

        //public async Task<PatientDto> GetPatientByUserIdAsync(int userId)
        //{
        //    var patient = await _patientDal.GetByUserIdAsync(userId);
        //    return PatientConverter.ToDto(patient);
        //}

        public async Task<PatientDto> AddPatientAsync(PatientDto patientDto)
        {
            // בדיקה שלא קיים כבר פציינט עם אותה תעודת זהות
            var existing = await _patientDal.GetByIdentityNumberAsync(patientDto.IdentityNumber);
            if (existing != null)
            {
                throw new InvalidOperationException("פציינט עם תעודת זהות זו כבר קיים במערכת.");
            }

            var entity = PatientConverter.ToEntity(patientDto);
            var created = await _patientDal.AddAsync(entity);
            return PatientConverter.ToDto(created);
        }

        public async Task<bool> UpdatePatientAsync(PatientDto patientDto)
        {
            var entity = PatientConverter.ToEntity(patientDto);
            return await _patientDal.UpdateAsync(entity);
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            return await _patientDal.DeleteAsync(id);
        }
    }
}
