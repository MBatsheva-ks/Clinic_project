using IBll;
using Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Clinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentBll _appointmentBll;

        public AppointmentsController(IAppointmentBll appointmentBll)
        {
            _appointmentBll = appointmentBll;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _appointmentBll.GetAllAppointmentsAsync();
            return Ok(appointments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentBll.GetAppointmentByIdAsync(id);
            if (appointment == null) return NotFound();
            return Ok(appointment);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var appointments = await _appointmentBll.GetAppointmentsByPatientAsync(patientId);
            return Ok(appointments);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetByDoctor(int doctorId)
        {
            var appointments = await _appointmentBll.GetAppointmentsByDoctorAsync(doctorId);
            return Ok(appointments);
        }

        [HttpGet("doctor/{doctorId}/schedule")]
        public async Task<IActionResult> GetDoctorSchedule(int doctorId, [FromQuery] DateTime date)
        {
            var appointments = await _appointmentBll.GetDoctorScheduleByDateAsync(doctorId, date);
            return Ok(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AppointmentDto appointmentDto)
        {
            try
            {
                var created = await _appointmentBll.AddAppointmentAsync(appointmentDto);
                return CreatedAtAction(nameof(GetById), new { id = created.AppointmentId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AppointmentDto appointmentDto)
        {
            if (id != appointmentDto.AppointmentId) return BadRequest("אי התאמה במזהה התור.");

            try
            {
                var updated = await _appointmentBll.UpdateAppointmentAsync(appointmentDto);
                if (!updated) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var cancelled = await _appointmentBll.CancelAppointmentAsync(id);
            if (!cancelled) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _appointmentBll.DeleteAppointmentAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
        [HttpGet("doctor/{doctorId}/available")]
        public async Task<IActionResult> GetAvailableSlots(int doctorId, [FromQuery] DateTime date)
        {
            try
            {
                return Ok(await _appointmentBll.GetAvailableSlotsAsync(doctorId, date));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("doctor/{doctorId}/available-days")]
        public async Task<IActionResult> GetAvailableDays(int doctorId)
        {
            try
            {
                return Ok(await _appointmentBll.GetAvailableDaysAsync(doctorId));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
