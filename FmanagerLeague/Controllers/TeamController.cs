using FmanagerLeague.Models;
using FmanagerLeague.Models.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;

namespace FmanagerLeague.Controllers
{
    public class TeamController : Controller
    {
        private readonly Data.ApplicationDbContext _context;
        private readonly IRepositryForTeams _teams;
        public TeamController(Data.ApplicationDbContext context, IRepositryForTeams teams)
        {
             _teams = teams;
            _context = context;
        }
        // GET: TeamController
        [HttpGet]
        public IActionResult Index()
        {
            var team= _teams.GetAll();
            return View(team);
        }
        // GET: TeamController/Create
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        // POST: TeamController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Team team)
        {
            
            _teams.Add(team);
            _context.SaveChanges();
            return RedirectToAction("Index", "Team");
        }
        

        // GET: TeamController/Edit/5
        public IActionResult Edit(int id)
        {
            return View();
        }

        // POST: TeamController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Team team)
        {
            _teams.Edit(team);
            _context.SaveChanges();
            return RedirectToAction("Index", "Team");
        }

        // GET: TeamController/Delete/5
        public IActionResult Delete(int Id,Team team)
        {
           var Item= _context.ListOfTeams.FirstOrDefault(t => t.Id == team.Id);
            if(Item !=null)
            return View(Item);
            else return NotFound("Invaild Id");
        }

        // POST: TeamController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Team team)
        {
            _teams.Delete(team);
            _context.SaveChanges();
            return RedirectToAction("Index", "Team");
        }
    }
    }
