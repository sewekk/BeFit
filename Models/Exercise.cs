using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Obciążenie jest wymagane.")]
        [Range(0, 1000, ErrorMessage = "Obciążenie musi być między 0 a 1000 kg.")]
        [Display(Name = "Obciążenie (kg)")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "Liczba serii jest wymagana.")]
        [Range(1, 100, ErrorMessage = "Liczba serii musi być między 1 a 100.")]
        [Display(Name = "Liczba serii")]
        public int NumOfSeries { get; set; }

        [Required(ErrorMessage = "Liczba powtórzeń jest wymagana.")]
        [Range(1, 1000, ErrorMessage = "Liczba powtórzeń musi być między 1 a 1000.")]
        [Display(Name = "Liczba powtórzeń")]
        public int NumOfReps { get; set; }

        [Required(ErrorMessage = "Typ ćwiczenia jest wymagany.")]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        public virtual ExerciseType? ExerciseType { get; set; }

        [Required(ErrorMessage = "Sesja treningowa jest wymagana.")]
        [Display(Name = "Sesja treningowa")]
        public int SessionId { get; set; }

        [Display(Name = "Sesja treningowa")]
        public virtual Session? Session { get; set; }
    }
}
