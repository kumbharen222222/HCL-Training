namespace HospitalAppointments.Mvc.Models;

public enum AppointmentStatus
{
    Booked = 0,     // just booked by the patient
    Confirmed = 1,  // the clinic confirmed it
    Completed = 2,  // the patient saw the doctor (final)
    Cancelled = 3   // stopped (final)
}
