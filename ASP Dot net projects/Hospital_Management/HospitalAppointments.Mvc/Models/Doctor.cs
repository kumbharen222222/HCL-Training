namespace HospitalAppointments.Mvc.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Fee { get; set; } // consultation fee, decimal for money

    public List<Appointment> Appointments { get; set; } = new(); // one doctor -> many appointments
}
