using System;
using System.Collections.Generic;
using System.Text;

namespace Dto
{
    public class PatientDto
    {
        public int PatientId { get; set; }
        public int? UserId { get; set; }
        public string IdentityNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string Phone { get; set; }
        public string? Address { get; set; }
        public string HealthFund { get; set; }
    }
}
