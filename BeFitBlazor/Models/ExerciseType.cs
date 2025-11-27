using System.ComponentModel.DataAnnotations;

namespace BeFitBlazor.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Egzersiz adı zorunludur.")]
        [Display(Name = "Egzersiz Adı (Exercise Name)")]
        [StringLength(50, ErrorMessage = "Egzersiz adı 50 karakterden uzun olamaz.")]
        public string Name { get; set; } = string.Empty;
    }
}