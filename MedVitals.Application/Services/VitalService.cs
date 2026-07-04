using System.Collections.Generic;
using MedVitals.Domain.Models;

namespace MedVitals.Application.Services
{
    public interface IVitalService
    {
        List<VitalLog> GetCriticalPatients(List<VitalLog> allLogs);
    }

    public class VitalService : IVitalService
    {
        // Prioritizing simple foreach loops over complex LINQ where-clauses for readability
        public List<VitalLog> GetCriticalPatients(List<VitalLog> allLogs)
        {
            var criticalLogs = new List<VitalLog>();

            foreach (var log in allLogs)
            {
                if (log.HeartRate > 100 || log.BloodPressureSystolic > 140)
                {
                    log.IsCritical = true;
                    criticalLogs.Add(log);
                }
            }

            return criticalLogs;
        }
    }
}
