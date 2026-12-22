using System.ComponentModel.DataAnnotations;

namespace HospitalAppointments.Mvc.ViewModels;

public class PatientFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the patient's name.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2 to 100 characters.")]
    [Display(Name = "Patient name")]
    public string Name { get; set; } = string.Empty;

    // RegularExpression = the text must match a pattern.
    // ^\d{10}$ = exactly 10 digits, nothing else.
    [Required(ErrorMessage = "Please enter a phone number.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be exactly 10 digits.")]
    [Display(Name = "Phone number")]
    public string Phone { get; set; } = string.Empty;

    [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
    public int Age { get; set; }

    public bool IsNew => Id == 0;
}
