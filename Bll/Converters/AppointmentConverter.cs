using Dal.Models;
using Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Dal.Converters
{
    public static class AppointmentConverter
    {
        public static AppointmentDto ToDto(Appointment appointment)
        {
            if (appointment == null) return null;

            return new AppointmentDto
            {
                AppointmentId = appointment.AppointmentId,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                DurationMinutes = appointment.DurationMinutes,
                Status = appointment.Status,
                Notes = appointment.Notes,
                CreatedAt = appointment.CreatedAt,
                PatientFullName = appointment.Patient != null
                    ? $"{appointment.Patient.FirstName} {appointment.Patient.LastName}"
                    : null,
                DoctorFullName = appointment.Doctor != null
                    ? $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}"
                    : null
            };
        }

        public static Appointment ToEntity(AppointmentDto dto)
        {
            if (dto == null) return null;

            return new Appointment
            {
                AppointmentId = dto.AppointmentId,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentDate = dto.AppointmentDate,
                DurationMinutes = dto.DurationMinutes,
                Status = dto.Status,
                Notes = dto.Notes,
                CreatedAt = dto.CreatedAt
            };
        }

        public static List<AppointmentDto> ToDtoList(IEnumerable<Appointment> appointments)
        {
            return appointments?.Select(ToDto).ToList() ?? new List<AppointmentDto>();
        }
    }
}
