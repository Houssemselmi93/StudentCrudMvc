using System.ComponentModel.DataAnnotations;

namespace StudentCrudMvc.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)] // Contrainte ajoutée ici
        [Display(Name = "Nom complet")]
        public string FullName { get; set; }

        [Required]
        [Range(18, 99)]
        [Display(Name = "Âge")]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Numéro de téléphone")]
        [Phone] // Validation pour numéro de téléphone
        public string PhoneNumber { get; set; }
    }
}
