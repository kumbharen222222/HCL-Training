using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; // [ValidateNever]
using Microsoft.AspNetCore.Mvc.Rendering;              // SelectListItem

namespace HospitalAppointments.Mvc.ViewModels;

public class BookAppointmentViewModel
{
    // ---- What the user CHOOSES (posted back) ----

    // int? (nullable) + [Required] = "nothing chosen yet" is possible,
    // and then the user sees our message instead of a default 0.
    [Required(ErrorMessage = "Please choose a doctor.")]
    [Display(Name = "Doctor")]
    public int? DoctorId { get; set; }

    [Required(ErrorMessage = "Please choose a patient.")]
    [Display(Name = "Patient")]
    public int? PatientId { get; set; }

    [Required(ErrorMessage = "Please choose a date.")]
    [DataType(DataType.Date)] // asp-for makes it <input type="date">
    [Display(Name = "Date")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Please choose a time slot.")]
    [Display(Name = "Time")]
    public string? Time { get; set; } // "09:00", "09:30" ...

    [Required(ErrorMessage = "Please write the reason for the visit.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Reason must be 3 to 200 characters.")]
    [Display(Name = "Reason for visit")]
    public string Reason { get; set; } = string.Empty;

    // ---- The OPTIONS for the dropdowns (NOT posted back) ----
    // The controller fills them every time it shows the form.
    // [ValidateNever] = don't validate these, they are only for showing.
    [ValidateNever] public List<SelectListItem> Doctors { get; set; } = new();
    [ValidateNever] public List<SelectListItem> Patients { get; set; } = new();
    [ValidateNever] public List<SelectListItem> TimeSlots { get; set; } = new();
}
