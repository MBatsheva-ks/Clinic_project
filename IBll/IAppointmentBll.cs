using Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace IBll
{
    public interface IAppointmentBll
    {
        Task<List<AppointmentDto>> GetAllAppointmentsAsync();
        Task<AppointmentDto> GetAppointmentByIdAsync(int id);
        Task<List<AppointmentDto>> GetAppointmentsByPatientAsync(int patientId);
        Task<List<AppointmentDto>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<List<AppointmentDto>> GetDoctorScheduleByDateAsync(int doctorId, DateTime date);
        Task<AppointmentDto> AddAppointmentAsync(AppointmentDto appointmentDto);
        Task<bool> UpdateAppointmentAsync(AppointmentDto appointmentDto);
        Task<bool> CancelAppointmentAsync(int id);
        Task<bool> DeleteAppointmentAsync(int id);
        Task<List<DateTime>> GetAvailableSlotsAsync(int doctorId, DateTime date);
        Task<List<DateOnly>> GetAvailableDaysAsync(int doctorId);
    }
}
