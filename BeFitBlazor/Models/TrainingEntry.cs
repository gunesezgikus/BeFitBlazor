using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFitBlazor.Models
{
    public class TrainingEntry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Egzersiz seçimi zorunludur.")]
        [Display(Name = "Egzersiz Tipi (Exercise Type)")]
        public int ExerciseTypeId { get; set; }

        [ForeignKey("ExerciseTypeId")]
        public ExerciseType? ExerciseType { get; set; }

        [Required]
        public int TrainingSessionId { get; set; }

        [ForeignKey("TrainingSessionId")]
        public TrainingSession? TrainingSession { get; set; }

        [Display(Name = "Ağırlık (Weight)")]
        [Range(0, 500, ErrorMessage = "Ağırlık 0 ile 500 kg arasında olmalıdır.")]
        public double Load { get; set; }

        [Display(Name = "Set Sayısı (Set Count)")]
        [Range(1, 50, ErrorMessage = "Set sayısı 1 ile 50 arasında olmalıdır.")]
        public int Sets { get; set; }

        [Display(Name = "Tekrar (Reps)")]
        [Range(1, 500, ErrorMessage = "Tekrar sayısı 1 ile 500 arasında olmalıdır.")]
        public int Reps { get; set; }
    }
}