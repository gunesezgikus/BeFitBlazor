using System.ComponentModel.DataAnnotations;

namespace BeFitBlazor.Models
{
    public class TrainingSession : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlangıç zamanı zorunludur.")]
        [Display(Name = "Başlangıç Zamanı (Start Time)")]
        public DateTime StartDateTime { get; set; }

        [Required(ErrorMessage = "Bitiş zamanı zorunludur.")]
        [Display(Name = "Bitiş Zamanı (End Time)")]
        public DateTime EndDateTime { get; set; }
        public string? UserId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDateTime < StartDateTime) 
            {
                yield return new ValidationResult("Bitiş zamanı başlangıçtan önce olamaz.", new[] { nameof(EndDateTime) });
            }
        }
    }
}