using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;

namespace FmanagerLeague.Services
{
    public class RepositryForTeams : IRepositryForTeams
    {
        private readonly Data.ApplicationDbContext _context;
        public RepositryForTeams(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        public Team Add(Team team,IFormCollection collection)
        {
            var teams = _context.ListOfTeams.Add(new Team
            {
                Id = team.Id,
                Name = team.Name.ToString(),
                Point = team.Point,
                TotalStrength = team.TotalStrength,
                ListOfPlayers = team.ListOfPlayers.ToList()
            });
            var Teams = _context.ListOfTeams.Add(team);
            _context.SaveChanges();
            return team;
        }

        public Team Delete(int id, Team team)
        {
            var Teams = _context.ListOfTeams.Find(id);
            _context.ListOfTeams.Remove(team);
            _context.SaveChanges();
            return Teams;
        }

        public Team Edit(int id, Team team)
        {
            var Teams = _context.ListOfTeams.Find(id);
            _context.ListOfTeams.Update(team);
            _context.SaveChanges();
            return Teams;
        }

        public List<Team> GetAll()
        {
            List<Team> Teams = _context.ListOfTeams.ToList();
            return Teams;
        }
    }
}
