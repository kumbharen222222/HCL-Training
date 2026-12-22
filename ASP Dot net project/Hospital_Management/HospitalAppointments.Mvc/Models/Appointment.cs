namespace HospitalAppointments.Mvc.Models;

public class Appointment
{
    public int Id { get; set; }

    public int DoctorId { get; set; }           // foreign key
    public Doctor? Doctor { get; set; }         // navigation

    public int PatientId { get; set; }          // foreign key
    public Patient? Patient { get; set; }       // navigation

    // The clinic's local date + time of the visit (e.g. 15 Dec 2026, 10:30)
    public DateTime AppointmentTime { get; set; }

    public string Reason { get; set; } = string.Empty;

    // SNAPSHOT: copied from Doctor.Fee at the moment of booking
    public decimal Fee { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
