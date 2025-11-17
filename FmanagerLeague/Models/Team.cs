using System.ComponentModel.DataAnnotations;

namespace FmanagerLeague.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; } = new int();
        [Required]
        public int Point { get; set; } = 0;
        [Required]
        public string Name { get; set; }
        [Required]
        public string CoachName { get; set; }
        [Required]
        public int Balance { get; set; }
        [Required]
        public int TotalStrength { get; set; } = 0;
        [Required]
        public List<Player> ListOfPlayers { get; set; }=new();
    }
}
