using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace FmanagerLeague.Controllers
{
    public class PlayerController : Controller
    {
        private readonly Data.ApplicationDbContext _context;
        private readonly IRepositryForTeams _repositryForTeams;
        private readonly IRepositryForPlayer _player;
        public PlayerController(Data.ApplicationDbContext context, IRepositryForPlayer player, IRepositryForTeams repositryForTeams)
        {
            _player = player;
            _context = context;
            _repositryForTeams = repositryForTeams;
        }
        // GET: HomeController1
        [HttpGet]
        public ActionResult IndexPlayer(Player players, Team team)
        {
            var player = _player.GetAll();
            return View(player);
        }
        [HttpGet]
        public ActionResult Index(Player players,Team team)
        {
            var player = _player.GetAll()
           .Where(p => p.TeamId == team.Id)
                     .ToList();
            return View(player);
        }

        // GET: HomeController1/Create
        [HttpGet]
        public ActionResult Create()
        {
             return View();
        }

        // POST: HomeController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Player player)
        {
            
            var team = _repositryForTeams.Get(player.TeamId);
            if(team.Balance > player.Price) {
                if (team == null)
                {
                    ModelState.AddModelError("", "Team not found.");
                    return View(player);
                }
                var rand = new Random();
                var power = rand.Next(1, 10);
                team.TotalStrength += power;
                var B=team.Balance -= player.Price;
                B = team.Balance;
                var playerTeam = player.TeamName = team;
                //.ListOfPlayers.Add(player);
                _repositryForTeams.Edit(team);
                _player.Add(player, team);
            }
            else
            {
                ModelState.AddModelError("", "You do not have enough Money to create a player.");
            }
            _context.SaveChanges();
            return RedirectToAction("Index", "Team");
        }

        // GET: HomeController1/Edit/5
        [HttpGet]
        public ActionResult Edit(int Id)
        {
            var player = _player.Get(Id);
            return View(player);
        }

        // POST: HomeController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int Id,Player player)
        {
            var team = _repositryForTeams.Get(player.TeamId);
             player.TeamName = team;
            //.ListOfPlayers.Add(player);
            //_repositryForTeams.Edit(team);
            _player.Edit(Id,player);
            _context.SaveChanges();
            return RedirectToAction("Index", "Player");
        }

        // GET: HomeController1/Delete/5
        public ActionResult Delete(int Id)
        {
            var player = _player.Get(Id);
            return View(player);
        }

        // POST: HomeController1/Delete/5
        [HttpPost]  
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int Id, Player player)
        {
            var team = _repositryForTeams.Get(player.TeamId);
            //var B=team.Balance += player.Price;
            //B = team.Balance;
            _player.Delete(Id, player);
            _context.SaveChanges();
            return RedirectToAction("Index", "Player");
        }
    }
}
