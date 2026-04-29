using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models;

public class SessionExercise
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Sesja treningowa jest wymagana.")]
    [Display(Name = "Sesja treningowa")]
    public int TrainingSessionId { get; set; }

    public TrainingSession? TrainingSession { get; set; }

    [Required(ErrorMessage = "Typ ćwiczenia jest wymagany.")]
    [Display(Name = "Typ ćwiczenia")]
    public int ExerciseTypeId { get; set; }

    public ExerciseType? ExerciseType { get; set; }

    [Required(ErrorMessage = "Liczba serii jest wymagana.")]
    [Range(1, 100, ErrorMessage = "Liczba serii musi być między 1 a 100.")]
    [Display(Name = "Liczba serii")]
    public int Sets { get; set; }

    [Required(ErrorMessage = "Liczba powtórzeń jest wymagana.")]
    [Range(1, 1000, ErrorMessage = "Liczba powtórzeń musi być między 1 a 1000.")]
    [Display(Name = "Liczba powtórzeń")]
    public int Reps { get; set; }

    [Required(ErrorMessage = "Obciążenie jest wymagane.")]
    [Range(0, 1000, ErrorMessage = "Obciążenie musi być między 0 a 1000 kg.")]
    [Display(Name = "Obciążenie (kg)")]
    [Column(TypeName = "decimal(8,2)")]
    public decimal Weight { get; set; }

    [StringLength(300, ErrorMessage = "Notatki nie mogą przekraczać 300 znaków.")]
    [Display(Name = "Notatki")]
    public string? Notes { get; set; }
}
