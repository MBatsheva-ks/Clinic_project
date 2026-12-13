using System;
using System.Collections.Generic;
using System.Text;

namespace Dto
{
    public class SpecialtyDto
    {
        public int SpecialtyId { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
