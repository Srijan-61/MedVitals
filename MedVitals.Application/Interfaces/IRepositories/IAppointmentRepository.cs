using MedVitals.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedVitals.Application.Interfaces.IRepositories
{
    public interface IAppointmentRepository
    {
        Task<Appointment?> GetByIdAsync(Guid id);
        Task<List<Appointment>> GetByPatientIdAsync(Guid patientId);
        Task<List<Appointment>> GetByDoctorIdAsync(Guid doctorId);
        Task<List<Appointment>> GetAllAsync();
        Task CreateAsync(Appointment appointment);
        Task UpdateAsync(Appointment appointment);
        Task DeleteAsync(Guid id);    

    }
}
