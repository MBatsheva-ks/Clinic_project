// BLL/Services/AppointmentBll.cs
using IBll;
using Dal.Converters;
using Dal.Interfaces;
using Dto;
using Bll.Converters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bll
{
    public class AppointmentBll : IAppointmentBll
    {
        private readonly IAppointmentDal _appointmentDal;
        private readonly IPatientDal _patientDal;
        private readonly IDoctorDal _doctorDal;

        // הזרקת תלויות (DI) דרך הבנאי — כולל גישה ל-Patient ו-Doctor לצורך ולידציה עסקית
        public AppointmentBll(
            IAppointmentDal appointmentDal,
            IPatientDal patientDal,
            IDoctorDal doctorDal)
        {
            _appointmentDal = appointmentDal;
            _patientDal = patientDal;
            _doctorDal = doctorDal;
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

        /// <summary>
        /// יצירת תור חדש עם ולידציה עסקית מלאה מול כמה ישויות: Patient, Doctor ו-Appointments קיימים.
        /// </summary>
        public async Task<AppointmentDto> AddAppointmentAsync(AppointmentDto appointmentDto)
        {
            // 1. בדיקת קלט בסיסית
            if (appointmentDto == null)
            {
                throw new InvalidOperationException("נתוני התור חסרים.");
            }

            if (appointmentDto.AppointmentDate <= DateTime.Now)
            {
                throw new InvalidOperationException("לא ניתן לקבוע תור לתאריך או שעה שכבר עברו.");
            }

            // 2. בדיקה שהפציינט קיים במערכת (Entity: Patient)
            var patient = await _patientDal.GetByIdAsync(appointmentDto.PatientId);
            if (patient == null)
            {
                throw new InvalidOperationException("הפציינט המבוקש לא קיים במערכת.");
            }

            // 3. בדיקה שהרופא קיים במערכת (Entity: Doctor)
            var doctor = await _doctorDal.GetByIdAsync(appointmentDto.DoctorId);
            if (doctor == null)
            {
                throw new InvalidOperationException("הרופא המבוקש לא קיים במערכת.");
            }

            // 4. קביעת משך תור ברירת מחדל אם לא הוזן ערך תקין
            if (appointmentDto.DurationMinutes <= 0)
            {
                appointmentDto.DurationMinutes = 15;
            }

            // 5. בדיקת התנגשות זמנים מול תורים פעילים קיימים (Entity: Appointment)
            bool hasConflict = await _appointmentDal.HasConflictAsync(
                appointmentDto.DoctorId,
                appointmentDto.PatientId,
                appointmentDto.AppointmentDate,
                appointmentDto.DurationMinutes);

            if (hasConflict)
            {
                throw new InvalidOperationException("קיימת התנגשות זמנים: הרופא או הפציינט תפוסים בטווח שעות זה.");
            }

            // 6. השלמת שדות מערכת אוטומטיים
            appointmentDto.Status = string.IsNullOrWhiteSpace(appointmentDto.Status)
                ? "Scheduled"
                : appointmentDto.Status;
            appointmentDto.CreatedAt = DateTime.Now;

            // 7. המרה ל-Entity, שמירה ב-DB ומיפוי חזרה ל-DTO
            var entity = AppointmentConverter.ToEntity(appointmentDto);
            var created = await _appointmentDal.AddAsync(entity);

            var resultDto = AppointmentConverter.ToDto(created);
            resultDto.PatientFullName = $"{patient.FirstName} {patient.LastName}";
            resultDto.DoctorFullName = $"{doctor.FirstName} {doctor.LastName}";

            return resultDto;
        }

        /// <summary>
        /// עדכון תור קיים כולל בדיקת התנגשויות (למעט התור הנוכחי עצמו).
        /// </summary>
        public async Task<bool> UpdateAppointmentAsync(AppointmentDto appointmentDto)
        {
            if (appointmentDto == null)
            {
                throw new InvalidOperationException("נתוני התור חסרים.");
            }

            // ודא שהתור אכן קיים לפני שמבצעים בדיקות נוספות
            var existingAppointment = await _appointmentDal.GetByIdAsync(appointmentDto.AppointmentId);
            if (existingAppointment == null)
            {
                return false;
            }

            // בדיקת קיום פציינט ורופא
            var patient = await _patientDal.GetByIdAsync(appointmentDto.PatientId);
            if (patient == null)
            {
                throw new InvalidOperationException("הפציינט המבוקש לא קיים במערכת.");
            }

            var doctor = await _doctorDal.GetByIdAsync(appointmentDto.DoctorId);
            if (doctor == null)
            {
                throw new InvalidOperationException("הרופא המבוקש לא קיים במערכת.");
            }

            if (appointmentDto.DurationMinutes <= 0)
            {
                appointmentDto.DurationMinutes = 15;
            }

            // אם התור לא מבוטל — בודקים שהמועד החדש לא מתנגש עם תור אחר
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

            // שומרים על תאריך היצירה המקורי כדי שלא יידרס ל-null בעדכון
            appointmentDto.CreatedAt = existingAppointment.CreatedAt;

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

        // הגדרות יומן המרפאה
        private const int StartHour = 8;
        private const int EndHour = 16;
        private const int SlotMinutes = 15;
        private const int DaysAhead = 30;

        public async Task<List<DateTime>> GetAvailableSlotsAsync(int doctorId, DateTime date)
        {
            var doctor = await _doctorDal.GetByIdAsync(doctorId);
            if (doctor == null)
                throw new InvalidOperationException("הרופא המבוקש לא קיים במערכת.");

            if (doctor == null || !doctor.IsActive)
                throw new InvalidOperationException("הרופא המבוקש לא קיים או אינו פעיל.");

            if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                return new List<DateTime>();

            // המרפאה סגורה בשישי ובשבת
            if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                return new List<DateTime>();

            var taken = await _appointmentDal.GetByDoctorAndDateAsync(doctorId, date);
            var slots = new List<DateTime>();
            var dayEnd = date.Date.AddHours(EndHour);

            for (var start = date.Date.AddHours(StartHour); start < dayEnd; start = start.AddMinutes(SlotMinutes))
            {
                var end = start.AddMinutes(SlotMinutes);
                bool isTaken = taken.Any(a =>
                    a.AppointmentDate < end &&
                    a.AppointmentDate.AddMinutes(a.DurationMinutes) > start);

                if (!isTaken && start > DateTime.Now)
                    slots.Add(start);
            }

            return slots;
        }

        public async Task<List<DateOnly>> GetAvailableDaysAsync(int doctorId)
        {
            var availableDays = new List<DateOnly>();

            for (int i = 0; i < DaysAhead; i++)
            {
                var day = DateTime.Today.AddDays(i);
                var slots = await GetAvailableSlotsAsync(doctorId, day);

                if (slots.Any())
                    availableDays.Add(DateOnly.FromDateTime(day));
            }

            return availableDays;
        }
    }
}