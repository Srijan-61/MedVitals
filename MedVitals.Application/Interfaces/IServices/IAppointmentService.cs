using MedVitals.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedVitals.Application.Interfaces.IServices
{
    public interface IAppointmentService
    {
        Task<ApiResponse<List<AppointmentResponseDto>>> GetAllAppointmentsAsync();
        Task<ApiResponse<AppointmentResponseDto>> GetAppointmentByIdAsync(Guid id);
        Task<ApiResponse<List<AppointmentResponseDto>>> GetByPatientIdAsync(Guid patientId);
        Task<ApiResponse<List<AppointmentResponseDto>>> GetByDoctorIdAsync(Guid doctorId);
        Task<ApiResponse<AppointmentResponseDto>> CreateAppointmentAsync(AppointmentCreateDto dto);
        Task<ApiResponse<AppointmentResponseDto>> UpdateAppointmentAsync(Guid id, AppointmentUpdateDto dto);
        Task<ApiResponse<string>> DeleteAppointmentAsync(Guid id);
    }
}
