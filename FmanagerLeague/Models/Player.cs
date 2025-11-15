using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace FmanagerLeague.Models
{
    public class Player
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string PlayerName { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public string Role { get; set; }
        [Required]
        public int TeamId { get; set; }
        [ForeignKey(nameof(TeamId))]
        [Required]
        public Team TeamName { get; set; } 
    }
}
