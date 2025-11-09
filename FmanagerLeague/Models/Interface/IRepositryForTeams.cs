using Microsoft.AspNetCore.Mvc;

namespace FmanagerLeague.Models.Interface
{
    public interface IRepositryForTeams
    {
        public Team Add(Team team);
        public Team Delete(Team team);
        public Team Edit(Team team);
        //public Team EditPlayer(Team team);
        public List<Team> GetAll();
        public Team Get(int id);
    }
}
