using Bll.Interfaces;
using Dal.Converters;
using Dal.Interfaces;
using Dto;
using System;
using System.Collections.Generic;
using System.Text;
using Dto;
using Dal.Converters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bll
{
    public class AppointmentBll : IAppointmentBll
    {
        private readonly IAppointmentDal _appointmentDal;

        public AppointmentBll(IAppointmentDal appointmentDal)
        {
            _appointmentDal = appointmentDal;
        }

        public async Task<List<AppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentDal.GetAllAsync();
            return AppointmentConverter.ToDtoList(appointments);
        }

        public async Task<AppointmentDto> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _appointmentDal.GetByIdAsync(id);
            return AppointmentConverter.ToDto(appointment);
        }

        public async Task<List<AppointmentDto>> GetAppointmentsByPatientAsync(int patientId)
        {
            var appointments = await _appointmentDal.GetByPatientIdAsync(patientId);
            return AppointmentConverter.ToDtoList(appointments);
        }

        public async Task<List<AppointmentDto>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            var appointments = await _appointmentDal.GetByDoctorIdAsync(doctorId);
            return AppointmentConverter.ToDtoList(appointments);
        }

        public async Task<List<AppointmentDto>> GetDoctorScheduleByDateAsync(int doctorId, DateTime date)
        {
            var appointments = await _appointmentDal.GetByDoctorAndDateAsync(doctorId, date);
            return AppointmentConverter.ToDtoList(appointments);
        }

        public async Task<AppointmentDto> AddAppointmentAsync(AppointmentDto appointmentDto)
        {
            if (appointmentDto.AppointmentDate <= DateTime.Now)
            {
                throw new InvalidOperationException("לא ניתן לקבוע תור לתאריך או שעה שכבר עברו.");
            }

            if (appointmentDto.DurationMinutes <= 0)
            {
                appointmentDto.DurationMinutes = 15; // ברירת מחדל אם לא הוזן משך תור
            }

            bool hasConflict = await _appointmentDal.HasConflictAsync(
                appointmentDto.DoctorId,
                appointmentDto.PatientId,
                appointmentDto.AppointmentDate,
                appointmentDto.DurationMinutes);

            if (hasConflict)
            {
                throw new InvalidOperationException("קיימת התנגשות זמנים: הרופא או הפציינט תפוסים בטווח שעות זה.");
            }

            appointmentDto.Status = string.IsNullOrWhiteSpace(appointmentDto.Status) ? "Scheduled" : appointmentDto.Status;
            appointmentDto.CreatedAt = DateTime.Now;

            var entity = AppointmentConverter.ToEntity(appointmentDto);
            var created = await _appointmentDal.AddAsync(entity);
            return AppointmentConverter.ToDto(created);
        }

        public async Task<bool> UpdateAppointmentAsync(AppointmentDto appointmentDto)
        {
            if (appointmentDto.Status != "Cancelled")
            {
                bool hasConflict = await _appointmentDal.HasConflictAsync(
                    appointmentDto.DoctorId,
                    appointmentDto.PatientId,
                    appointmentDto.AppointmentDate,
                    appointmentDto.DurationMinutes,
                    excludeAppointmentId: appointmentDto.AppointmentId);

                if (hasConflict)
                {
                    throw new InvalidOperationException("לא ניתן לעדכן את התור עקב התנגשות זמנים.");
                }
            }

            var entity = AppointmentConverter.ToEntity(appointmentDto);
            return await _appointmentDal.UpdateAsync(entity);
        }

        public async Task<bool> CancelAppointmentAsync(int id)
        {
            return await _appointmentDal.UpdateStatusAsync(id, "Cancelled");
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            return await _appointmentDal.DeleteAsync(id);
        }
    }
}
