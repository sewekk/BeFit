using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Models;

public class TrainingSession
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Data i godzina rozpoczęcia jest wymagana.")]
    [Display(Name = "Rozpoczęcie")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Data i godzina zakończenia jest wymagana.")]
    [Display(Name = "Zakończenie")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime EndTime { get; set; }

    [StringLength(300, ErrorMessage = "Notatki nie mogą przekraczać 300 znaków.")]
    [Display(Name = "Notatki")]
    public string? Notes { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }

    public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
}
