using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace FmanagerLeague.Services
{
    public class RepositryForTeams : IRepositryForTeams
    {
        private readonly Data.ApplicationDbContext _context;
        public RepositryForTeams(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        public Team Add(Team team)
        {

            var Teams = _context.ListOfTeams.Add(new Team
            {
                Id = team.Id,
                Name = team.Name,
                Point = team.Point = 0,
                TotalStrength = team.TotalStrength = 0,
                CoachName = team.CoachName,
                Balance= team.Balance = 1000000000,
                ListOfPlayers = team.ListOfPlayers.ToList(),
            });
            _context.SaveChanges();
            return team;
        }

        public Team Delete(Team team)
        {
            var existingTeam = _context.ListOfTeams.FirstOrDefault(t => t.Id == team.Id);
             if (existingTeam != null)
             {
              _context.ListOfTeams.Remove(existingTeam);
              _context.SaveChanges();
             }
            return team;

        }

        public Team Edit(Team team)
        {
            var local = _context.ListOfTeams
                .Local.
                FirstOrDefault(entry => entry.Id == team.Id);
            if (string.IsNullOrEmpty(team.Name))
            {
                throw new Exception("Team name cannot be empty.");
            }
            //var Teams = _context.ListOfTeams.Find(team.Id);
            _context.ListOfTeams.Update(team);
            _context.SaveChanges();
            return team;
        }
        //public Team EditPlayer(Team team)
        //{
        //    //var Teams = _context.ListOfTeams.Find(team.Id);
        //    _context.ListOfTeams.Update(team);
        //    _context.SaveChanges();
        //    return team;
        //}
        //public Team GetPlayerTeamName(string Name)
        //{
        //    return _context.ListOfTeams.FirstOrDefault(t => t.Name == Name) ?? new();

        //}

        public Team Get(int id)
        {
            return _context.ListOfTeams.FirstOrDefault(t => t.Id == id);
           
        }

        public List<Team> GetAll()
        {
            List<Team> Teams = _context.ListOfTeams.OrderByDescending(x => x.Point).ToList();
            return Teams;
        }
    }
}
