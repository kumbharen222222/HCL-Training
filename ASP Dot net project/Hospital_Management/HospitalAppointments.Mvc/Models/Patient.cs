namespace HospitalAppointments.Mvc.Models;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty; // text, not int: "0987..." would lose the 0
    public int Age { get; set; }

    public List<Appointment> Appointments { get; set; } = new(); // one patient -> many appointments
}
