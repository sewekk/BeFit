using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    public class Session
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Data rozpoczęcia jest wymagana.")]
        [Display(Name = "Rozpoczęcie")]
        public DateTime Start { get; set; }

        [Required(ErrorMessage = "Data zakończenia jest wymagana.")]
        [Display(Name = "Zakończenie")]
        public DateTime End { get; set; }

        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }
    }
}
