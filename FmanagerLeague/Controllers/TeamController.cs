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
        public ActionResult Index()
        {
            var team= _teams.GetAll();
            return View(team);
        }
        // GET: TeamController/Create
        [HttpGet]
        public ActionResult Create()
        {

            return View();
        }

        // POST: TeamController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Team team)
        {
            //var Teams = _teams.Add(team);
            //_context.ListOfTeams.Add(Teams);
            //_context.SaveChanges();
            return View();
        }
        

        // GET: TeamController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TeamController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TeamController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TeamController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
