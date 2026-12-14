using Dal.Models;
using Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dal.Converters
{
    public static class PatientConverter
    {
        public static PatientDto ToDto(Patient patient)
        {
            if (patient == null) return null;

            return new PatientDto
            {
                PatientId = patient.PatientId,
                UserId = patient.UserId,
                IdentityNumber = patient.IdentityNumber,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Phone = patient.Phone,
                Address = patient.Address,
                HealthFund = patient.HealthFund
            };
        }

        public static Patient ToEntity(PatientDto dto)
        {
            if (dto == null) return null;

            return new Patient
            {
                PatientId = dto.PatientId,
                UserId = dto.UserId,
                IdentityNumber = dto.IdentityNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Phone = dto.Phone,
                Address = dto.Address,
                HealthFund = dto.HealthFund
            };
        }

        public static List<PatientDto> ToDtoList(IEnumerable<Patient> patients)
        {
            return patients?.Select(ToDto).ToList() ?? new List<PatientDto>();
        }
    }
}
