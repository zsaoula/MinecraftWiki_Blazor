using System.ComponentModel.DataAnnotations;

namespace SaveYourServer.Models
{
    public class ServerModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
        [RegularExpression(@"^[a-z'A-Z'-'\s]{1,40}$", ErrorMessage = "Seulement les caractères en minuscule sont acceptées.")]
        public string Name { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
        public string Ip { get; set; }

        [Range(1, 125000, ErrorMessage ="Votre valeur doit etre comprise entre 10 et 125000")]
        public int NumberPeopleMax { get; set; }

        [Required(ErrorMessage = "Veuilliez précisez quel sont les types du serveur.")]
        public List<string> Type { get; set; }

        [Required(ErrorMessage = "Votre serveur doit contenir au minimum une version.")]
        public List<string> Version { get; set; }

        public DateTime CreatedDate { get; set; }

        [Required]
        [Range(typeof(bool), "true", "true", ErrorMessage = "Vous devez accepter les conditions.")]
        public bool AcceptCondition { get; set; }

        [Required(ErrorMessage = "L'image du serveur est obligatoire !")]
        public byte[] Image { get; set; }
    }
}
