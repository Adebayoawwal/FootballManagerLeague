using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace FmanagerLeague.Services
{
    public class RepositryForPlayer : IRepositryForPlayer
    {
        private readonly Data.ApplicationDbContext _context;
        public RepositryForPlayer(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        public Player Add(Player player)
        {
            player =new Player {Id = player.Id,PlayerName=player.PlayerName,Age=player.Age,Price=player.Price,Description=player.Description,Role=player.Role};
            var players=_context.listOfPlayers.Add(player);
            _context.SaveChanges();
            return player;
        }

        public Player Delete(int id, Player player)
        {
            var players = _context.listOfPlayers.Find(id);
            _context.listOfPlayers.Remove(player);
            _context.SaveChanges();
            return players;
        }

        public Player Edit(int id, Player player)
        {
            var players = _context.listOfPlayers.Find(id);
            _context.listOfPlayers.Update(player);
            _context.SaveChanges();
            return players;
        }

        public List<Player> GetAll()
        {
            List<Player> players = _context.listOfPlayers.ToList();
            return players;
        }
    }
}
