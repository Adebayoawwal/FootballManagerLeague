using Microsoft.AspNetCore.Mvc;

namespace FmanagerLeague.Models.Interface
{
    public interface IRepositryForPlayer
    {
        public Player Add(Player player, Team team);
        public Player Delete(int id, Player player);
        public Player Edit(int id, Player player);
        public List<Player> GetAll();
        public Player Get(int id);

    }
}
