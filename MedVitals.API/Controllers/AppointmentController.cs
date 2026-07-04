using MedVitals.Application.DTOs;
using MedVitals.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedVitals.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<AppointmentResponseDto>>>> GetAll()
        {
            var result = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AppointmentResponseDto>>> GetById(Guid id)
        {
            var result = await _appointmentService.GetAppointmentByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<ApiResponse<List<AppointmentResponseDto>>>> GetByPatientId(Guid patientId)
        {
            var result = await _appointmentService.GetByPatientIdAsync(patientId);
            return Ok(result);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<ApiResponse<List<AppointmentResponseDto>>>> GetByDoctorId(Guid doctorId)
        {
            var result = await _appointmentService.GetByDoctorIdAsync(doctorId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<AppointmentResponseDto>>> Create([FromBody] AppointmentCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = new List<string>();
                foreach (var state in ModelState.Values)
                {
                    foreach (var error in state.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
                return BadRequest(ApiResponse<AppointmentResponseDto>.ErrorResponse("Validation failed.", errors));
            }

            var result = await _appointmentService.CreateAppointmentAsync(dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<AppointmentResponseDto>>> Update(Guid id, [FromBody] AppointmentUpdateDto dto)
        {
            var result = await _appointmentService.UpdateAppointmentAsync(id, dto);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(Guid id)
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}
