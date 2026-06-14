using System.Linq;
using Microsoft.AspNetCore.Mvc;
using FoodTastingCompetitionReportSystem.Data;
using FoodTastingCompetitionReportSystem.Models;
using FoodTastingCompetitionReportSystem.Services;

namespace FoodTastingCompetitionReportSystem.Controllers
{
    public class OrganizersScreenController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ScoringService _scoringService;

        public OrganizersScreenController(AppDbContext db, ScoringService scoringService)
        {
            _db = db;
            _scoringService = scoringService;
        }

        // ── GET: /OrganizersScreen ───────────────────────────────
        [HttpGet]
        public IActionResult Index()
        {
            var participants = _db.Participants
                .OrderBy(p => p.Name)
                .ToList();

            string? defaultPartID = participants.FirstOrDefault()?.PartID;

            var vm = new OrganizersScreenViewModel
            {
                Participants = participants,
                SelectedPartID = defaultPartID,
                Summary = defaultPartID != null
                    ? _scoringService.GetParticipantSummary(defaultPartID)
                    : null
            };

            return View(vm);
        }

        // ── POST: Load participant summary ───────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LoadParticipant(string partID)
        {
            var participants = _db.Participants
                .OrderBy(p => p.Name)
                .ToList();

            var vm = new OrganizersScreenViewModel
            {
                Participants = participants,
                SelectedPartID = partID,
                Summary = _scoringService.GetParticipantSummary(partID)
            };

            return View("Index", vm);
        }
    }
}