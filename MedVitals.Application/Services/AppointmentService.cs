using MedVitals.Application.DTOs;
using MedVitals.Application.Interfaces.IRepositories;
using MedVitals.Application.Interfaces.IServices;
using MedVitals.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedVitals.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<ApiResponse<List<AppointmentResponseDto>>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();

            var responseList = new List<AppointmentResponseDto>();

            foreach (var appointment in appointments)
            {
                var dto = MapToResponseDto(appointment);
                responseList.Add(dto);
            }

            return ApiResponse<List<AppointmentResponseDto>>.SuccessResponse(responseList, "Appointments retrieved successfully.");
        }

        public async Task<ApiResponse<AppointmentResponseDto>> GetAppointmentByIdAsync(Guid id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null)
            {
                return ApiResponse<AppointmentResponseDto>.ErrorResponse("Appointment not found.");
            }

            var response = MapToResponseDto(appointment);
            return ApiResponse<AppointmentResponseDto>.SuccessResponse(response, "Appointment retrieved successfully.");
        }

        public async Task<ApiResponse<List<AppointmentResponseDto>>> GetByPatientIdAsync(Guid patientId)
        {
            var appointments = await _appointmentRepository.GetByPatientIdAsync(patientId);

            var responseList = new List<AppointmentResponseDto>();

            foreach (var appointment in appointments)
            {
                var dto = MapToResponseDto(appointment);
                responseList.Add(dto);
            }

            return ApiResponse<List<AppointmentResponseDto>>.SuccessResponse(responseList, "Appointments retrieved successfully.");
        }

        public async Task<ApiResponse<List<AppointmentResponseDto>>> GetByDoctorIdAsync(Guid doctorId)
        {
            var appointments = await _appointmentRepository.GetByDoctorIdAsync(doctorId);

            var responseList = new List<AppointmentResponseDto>();

            foreach (var appointment in appointments)
            {
                var dto = MapToResponseDto(appointment);
                responseList.Add(dto);
            }

            return ApiResponse<List<AppointmentResponseDto>>.SuccessResponse(responseList, "Appointments retrieved successfully.");
        }

        public async Task<ApiResponse<AppointmentResponseDto>> CreateAppointmentAsync(AppointmentCreateDto dto)
        {
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                ScheduledAt = dto.ScheduledAt,
                Reason = dto.Reason,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                IsCompleted = false
            };

            await _appointmentRepository.CreateAsync(appointment);

            // Reload to get navigation properties
            var created = await _appointmentRepository.GetByIdAsync(appointment.Id);
            var response = MapToResponseDto(created!);

            return ApiResponse<AppointmentResponseDto>.SuccessResponse(response, "Appointment created successfully.");
        }

        public async Task<ApiResponse<AppointmentResponseDto>> UpdateAppointmentAsync(Guid id, AppointmentUpdateDto dto)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null)
            {
                return ApiResponse<AppointmentResponseDto>.ErrorResponse("Appointment not found.");
            }

            if (dto.ScheduledAt.HasValue) appointment.ScheduledAt = dto.ScheduledAt.Value;
            if (dto.Reason != null) appointment.Reason = dto.Reason;
            if (dto.IsCompleted.HasValue) appointment.IsCompleted = dto.IsCompleted.Value;

            await _appointmentRepository.UpdateAsync(appointment);

            var updated = await _appointmentRepository.GetByIdAsync(appointment.Id);
            var response = MapToResponseDto(updated!);

            return ApiResponse<AppointmentResponseDto>.SuccessResponse(response, "Appointment updated successfully.");
        }

        public async Task<ApiResponse<string>> DeleteAppointmentAsync(Guid id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null)
            {
                return ApiResponse<string>.ErrorResponse("Appointment not found.");
            }

            await _appointmentRepository.DeleteAsync(id);

            return ApiResponse<string>.SuccessResponse("Deleted", "Appointment deleted successfully.");
        }

        private AppointmentResponseDto MapToResponseDto(Appointment appointment)
        {
            return new AppointmentResponseDto
            {
                Id = appointment.Id,
                ScheduledAt = appointment.ScheduledAt,
                Reason = appointment.Reason,
                IsCompleted = appointment.IsCompleted,
                PatientName = appointment.Patient?.AppUser?.FullName ?? string.Empty,
                DoctorName = appointment.Doctor?.AppUser?.FullName ?? string.Empty
            };
        }
    }
}
