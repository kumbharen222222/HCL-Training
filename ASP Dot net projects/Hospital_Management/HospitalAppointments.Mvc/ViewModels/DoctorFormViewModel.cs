using System.ComponentModel.DataAnnotations;

namespace HospitalAppointments.Mvc.ViewModels;

public class DoctorFormViewModel
{
    public int Id { get; set; } // 0 = new doctor

    [Required(ErrorMessage = "Please enter the doctor's name.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be 3 to 100 characters.")]
    [Display(Name = "Doctor name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a specialization.")]
    [StringLength(60, ErrorMessage = "Specialization can be at most 60 characters.")]
    public string Specialization { get; set; } = string.Empty;

    [Range(100, 10_000, ErrorMessage = "Fee must be between ₹100 and ₹10,000.")]
    [Display(Name = "Consultation fee (₹)")]
    public decimal Fee { get; set; }

    public bool IsNew => Id == 0;
}
