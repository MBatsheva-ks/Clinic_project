using System;
using System.Collections.Generic;
using System.Text;

namespace Dto
{
    public class DoctorDto
    {
        public int DoctorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string LicenseNumber { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int SpecialtyId { get; set; }
        public string? SpecialtyName { get; set; }
        public decimal ConsultationFee { get; set; }
        public bool IsActive { get; set; }
    }
}
