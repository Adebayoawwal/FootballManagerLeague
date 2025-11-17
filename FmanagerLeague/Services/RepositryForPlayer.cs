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
        public Player Add(Player player,Team team)
        {
            var Player = _context.listOfPlayers.Add(new Player
            {
                Id= player.Id,
                PlayerName = player.PlayerName,
                Price = player.Price=10000,
                Description = player.Description,
                Age = player.Age,
                Role = player.Role,
                TeamId = team.Id,
                TeamName = team,
            });

            if (team == null)
            {
                throw new Exception("Team does not exist.");
            }
            _context.SaveChanges();
            return player;
        }

        public Player Delete(int id, Player player)
        {
            var existing = _context.listOfPlayers.Local.FirstOrDefault(p => p.Id == player.Id);
            if (existing != null)
            {
                _context.Entry(existing).State = EntityState.Detached;
            }
            _context.listOfPlayers.Remove(player);
            _context.SaveChanges();
            return player;
        }

        public Player Edit(int id, Player player)
        {
            var existing = _context.listOfPlayers.Local.FirstOrDefault(p => p.Id == player.Id);
            if (existing != null)
            {
                _context.Entry(existing).State = EntityState.Detached;
            }

            _context.listOfPlayers.Update(player);

            _context.SaveChanges();
            return player;
        }
        public Player Get(int id)
        {
            
           return _context.listOfPlayers.FirstOrDefault(t => t.Id == id)?? new();

        }
        public List<Player> GetAll()
        {
            List<Player> players = _context.listOfPlayers.ToList();
            return players;
        }
    }
}
