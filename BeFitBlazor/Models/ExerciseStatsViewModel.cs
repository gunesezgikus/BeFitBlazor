using System.ComponentModel.DataAnnotations;

namespace BeFitBlazor.Models
{
    
    public class ExerciseStatsViewModel
    {
        [Display(Name = "Exercise")]
        public string ExerciseName { get; set; } = string.Empty;

        [Display(Name = "Sessions (Last 4 Weeks)")]
        public int Frequency { get; set; }

        [Display(Name = "Total Reps")]
        public int TotalReps { get; set; } 

        [Display(Name = "Max Load (kg)")]
        public double MaxLoad { get; set; }

        [Display(Name = "Avg Load (kg)")]
        public double AvgLoad { get; set; }
    }
}