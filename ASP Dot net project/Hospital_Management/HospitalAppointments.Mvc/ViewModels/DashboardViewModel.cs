using HospitalAppointments.Mvc.Models;

namespace HospitalAppointments.Mvc.ViewModels;

public record DashboardViewModel(
    int DoctorCount,
    int PatientCount,
    int TodayCount,                    // today's appointments (not cancelled)
    decimal FeesCollected,             // fees of Completed appointments
    List<Appointment> RecentAppointments); // 5 newest

public record ErrorViewModel(string? RequestId);
