using System;
using System.Collections.Generic;
using System.Text;

namespace Dto
{
    public class AppointmentDto
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int DurationMinutes { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public DateTime? CreatedAt { get; set; }

        // שדות עזר לתצוגה נוחה ב-Angular (מתמלאים בשליפה אם בוצע Include)
        public string PatientFullName { get; set; }
        public string DoctorFullName { get; set; }
    }
}
