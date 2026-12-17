using Dal.Interfaces;
using Dal.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Dal
{
    public class AppointmentDal : IAppointmentDal
    {
        private readonly ClinicDBContext _context;

        public AppointmentDal(ClinicDBContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsNoTracking()
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<Appointment> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);
        }

        public async Task<List<Appointment>> GetByPatientIdAsync(int patientId)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetByDoctorIdAsync(int doctorId)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .AsNoTracking()
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateTime date)
        {
            var dayStart = date.Date;
            var dayEnd = dayStart.AddDays(1);

            return await _context.Appointments
                .Include(a => a.Patient)
                .AsNoTracking()
                .Where(a => a.DoctorId == doctorId
                            && a.AppointmentDate >= dayStart
                            && a.AppointmentDate < dayEnd
                            && a.Status != "Cancelled")
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<bool> HasConflictAsync(int doctorId, int patientId, DateTime startTime, int durationMinutes, int? excludeAppointmentId = null)
        {
            var endTime = startTime.AddMinutes(durationMinutes);

            return await _context.Appointments
                .AsNoTracking()
                .AnyAsync(a =>
                    a.Status != "Cancelled" &&
                    (!excludeAppointmentId.HasValue || a.AppointmentId != excludeAppointmentId.Value) &&
                    (a.DoctorId == doctorId || a.PatientId == patientId) &&
                    a.AppointmentDate < endTime &&
                    a.AppointmentDate.AddMinutes(a.DurationMinutes) > startTime);
        }

        public async Task<Appointment> AddAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task<bool> UpdateAsync(Appointment appointment)
        {
            var existing = await _context.Appointments.FindAsync(appointment.AppointmentId);
            if (existing == null) return false;

            _context.Entry(existing).CurrentValues.SetValues(appointment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int id, string newStatus)
        {
            var existing = await _context.Appointments.FindAsync(id);
            if (existing == null) return false;

            existing.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return false;

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
