using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace FmanagerLeague.Services
{
    public class MatchRepositry : IMatchRepositry
    {
        private readonly Data.ApplicationDbContext _context;
        public MatchRepositry(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        public Match Add(Match match, Team team)
        {
                var Match = _context.Match.Add(new Match
                {
                    Id = match.Id,
                    TeamId = match.TeamId,
                    TeamId2 = match.TeamId2,
                    AwaysTeam2 = team,
                    HomeTeam1 = team,
                    Goal1 = match.Goal1,
                    Goal2 = match.Goal2,

                });
                _context.SaveChanges();
                return match;
        }
        public Match Get(int id, int Id2)
        {
            return _context.Match.FirstOrDefault(t => t.TeamId == id && t.TeamId2 == Id2);
        }

        public List<Match> GetAll()
        {
            List<Match> match = _context.Match?.ToList() ?? new List<Match>();
            return match;
        }
    }
}
