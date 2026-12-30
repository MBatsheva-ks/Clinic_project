using Dal.Interfaces;
using Dal.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Dal
{
    public class PatientDal : IPatientDal
    {
        private readonly ClinicDBContext _context;

        public PatientDal(ClinicDBContext context)
        {
            _context = context;
        }

        public async Task<List<Patient>> GetAllAsync()
        {
            return await _context.Patients.AsNoTracking().ToListAsync();
        }

        public async Task<Patient> GetByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }

        public async Task<Patient> GetByIdentityNumberAsync(string identityNumber)
        {
            return await _context.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.IdentityNumber == identityNumber);
        }
        //פונקציה מיותרת
        //public async Task<Patient> GetByUserIdAsync(int userId)
        //{
        //    return await _context.Patients
        //        .AsNoTracking()
        //        .FirstOrDefaultAsync(p => p.UserId == userId);
        //}

        public async Task<Patient> AddAsync(Patient patient)
        {
            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<bool> UpdateAsync(Patient patient)
        {
            var existing = await _context.Patients.FindAsync(patient.PatientId);
            if (existing == null) return false;

            _context.Entry(existing).CurrentValues.SetValues(patient);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.MedicalRecord)
                .FirstOrDefaultAsync(p => p.PatientId == id);
            if (patient == null) return false;

            var appointments = patient.Appointments.ToList();
            var records = appointments
                .Where(a => a.MedicalRecord != null)
                .Select(a => a.MedicalRecord)
                .ToList();

            _context.MedicalRecords.RemoveRange(records);
            _context.Appointments.RemoveRange(appointments);
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<int> GetAppointmentsCountLazyAsync(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return -1;

            // ברגע שניגשים ל-patient.Appointments ללא Include,
            // EF Core שולח אוטומטית שאילתת SELECT נוספת ל-SQL Server (Lazy Loading)!
            return patient.Appointments.Count;
        }
    }
}
