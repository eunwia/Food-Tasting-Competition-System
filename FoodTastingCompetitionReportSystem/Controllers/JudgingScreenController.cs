using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FoodTastingCompetitionReportSystem.Data;
using FoodTastingCompetitionReportSystem.Models;
using FoodTastingCompetitionReportSystem.Services;

namespace FoodTastingCompetitionReportSystem.Controllers
{
    public class JudgingScreenController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ImportService _importService;
        private readonly ScoringService _scoringService;

        public JudgingScreenController(AppDbContext db, ImportService importService, ScoringService scoringService)
        {
            _db = db;
            _importService = importService;
            _scoringService = scoringService;
        }

        // ── GET: /JudgingScreen ──────────────────────────────────
        [HttpGet]
        public IActionResult Index()
        {
            var vm = BuildViewModel("All Rounds", null, null, false);
            return View(vm);
        }

        // ── POST: Import data file ───────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Import(IFormFile? dataFile)
        {
            if (dataFile == null || dataFile.Length == 0)
            {
                var errVm = BuildViewModel("All Rounds", null, "No file selected.", true);
                return View("Index", errVm);
            }

            // Save uploaded file to temp path
            string tempPath = Path.Combine(Path.GetTempPath(), dataFile.FileName);
            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                dataFile.CopyTo(stream);
            }

            // Validate
            if (!_importService.ValidateFile(tempPath, out string errMsg))
            {
                var errVm = BuildViewModel("All Rounds", null, "invalid data file selected", true);
                return View("Index", errVm);
            }

            // Import
            int rows = _importService.Import(tempPath);

            var vm = BuildViewModel("All Rounds", null, $"Total number of database rows imported: {rows}", false);
            vm.DataFilePath = $"{tempPath} ({dataFile.FileName})";
            return View("Index", vm);
        }

        // ── POST: Clear Import ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearImport()
        {
            _importService.ClearImportedTables();
            var vm = BuildViewModel("All Rounds", null, null, false);
            vm.DataFilePath = null;
            return View("Index", vm);
        }

        // ── POST: Generate Result ────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateResult(string roundType, int? roundID, string? dataFilePath)
        {
            var results = _scoringService.GenerateResults(roundType, roundID);
            var vm = BuildViewModel(roundType, roundID, null, false);
            vm.Results = results;
            vm.DataFilePath = dataFilePath;
            vm.TotalRounds = GetTotalRoundsForFilter(roundType, roundID);
            return View("Index", vm);
        }

        // ────────────────────────────────────────────────────────
        private JudgingScreenViewModel BuildViewModel(
            string roundType, int? roundID, string? message, bool isError)
        {
            var rounds = _db.Rounds.OrderBy(r => r.RoundNumber).ToList();

            return new JudgingScreenViewModel
            {
                SelectedRoundType = roundType,
                SelectedRoundID = roundID,
                Rounds = rounds,
                TotalRounds = GetTotalRoundsForFilter(roundType, roundID),
                Message = message,
                IsError = isError
            };
        }

        private int GetTotalRoundsForFilter(string roundType, int? roundID)
        {
            if (roundID.HasValue) return 1;

            return roundType switch
            {
                "All Judge Only Rounds" => _db.Rounds.Count(r => r.RoundType == "Judge"),
                "All Vote Only Rounds" => _db.Rounds.Count(r => r.RoundType == "Vote"),
                "All 2 in 1 Only Rounds" => _db.Rounds.Count(r => r.RoundType == "2in1"),
                _ => _db.Rounds.Count()
            };
        }
    }
}