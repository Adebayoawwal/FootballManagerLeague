using AspNetCoreGeneratedDocument;
using FmanagerLeague.Data;
using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using Match = FmanagerLeague.Models.Match;

namespace FmanagerLeague.Controllers
{
    public class MatchController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchRepositry _match;
        private readonly IRepositryForTeams _teams;
        public MatchController(ApplicationDbContext context, IMatchRepositry match, IRepositryForTeams teams)
        {

            _match = match;
            _teams = teams;
            _context = context;
        }
        public ActionResult MatchIndex()
        {
            return View(_teams.GetAll());
        }
        // GET: MatchController/Create
        [HttpGet]
        public ActionResult CreateMatch(int homeTeamId, int awayTeamId)
        {
            var match = new Match
            {
                TeamId = homeTeamId,
                TeamId2 = awayTeamId
            };
            return View(match);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMatch(Match match)
        {
               var homeTeam = _context.ListOfTeams.FirstOrDefault(t => t.Id == match.TeamId);
                var awayTeam = _context.ListOfTeams.FirstOrDefault(t => t.Id == match.TeamId2);

                if (homeTeam == null || awayTeam == null)
                {
                    return NotFound("One or both teams were not found.");
                }

                var rand = new Random();
                var goal1 = rand.Next(0, 5);
                var goal2 = rand.Next(0, 5);
                match.HomeTeam1 = homeTeam;
            match.AwaysTeam2=awayTeam;
                match.Goal1 = goal1;
                match.Goal2 = goal2;

                if (goal1 > goal2)
                {
                    homeTeam.Point += 3;
                    _teams.Edit(homeTeam);
                    return RedirectToAction("Index", "Team");
                }
                else if (goal2 > goal1)
                {
                    awayTeam.Point += 3;
                    _teams.Edit(awayTeam);
                    return RedirectToAction("Index", "Team");
                }
                else
                {
                    homeTeam.Point += 1;
                    awayTeam.Point += 1;
                    _teams.Edit(awayTeam);
                }
                _context.Match.Add(match);
                _context.SaveChanges();

                return RedirectToAction("Index", "Team");
        }


    }
}
