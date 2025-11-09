using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FmanagerLeague.Models
{
    public class Match
    {
        [Key]
        public Guid Id { get; set; }
        public int TeamId { get; set; } = 0;
        [ForeignKey(nameof(TeamId))]
        public Team HomeTeam1 { get; set; }
        public int TeamId2 { get; set; }= 0;
        [ForeignKey(nameof(TeamId2))]
        public Team AwaysTeam2 { get; set; }
        public int Goal1 { get; set; }
        public int Goal2 { get; set; }
    }
}
