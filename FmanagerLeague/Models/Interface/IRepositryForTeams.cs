using Microsoft.AspNetCore.Mvc;

namespace FmanagerLeague.Models.Interface
{
    public interface IRepositryForTeams
    {
        public Team Add(Team team, IFormCollection collection);
        public Team Delete(int id, Team team);
        public Team Edit(int id, Team team);
        public List<Team> GetAll();
    }
}
