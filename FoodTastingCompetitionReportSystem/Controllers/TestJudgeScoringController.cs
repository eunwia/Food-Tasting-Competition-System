using System.Linq;
using Microsoft.AspNetCore.Mvc;
using FoodTastingCompetitionReportSystem.Data;
using FoodTastingCompetitionReportSystem.Models;
using FoodTastingCompetitionReportSystem.Services;

namespace FoodTastingCompetitionReportSystem.Controllers
{
    public class TestJudgeScoringController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ScoringService _scoringService;

        public TestJudgeScoringController(AppDbContext db, ScoringService scoringService)
        {
            _db = db;
            _scoringService = scoringService;
        }

        // ── GET: /TestJudgeScoring ───────────────────────────────
        [HttpGet]
        public IActionResult Index()
        {
            var vm = BuildViewModel();
            return View(vm);
        }

        // ── POST: Compute weighted score ─────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Compute(TestJudgeScoringViewModel input)
        {
            var vm = BuildViewModel();
            vm.Wt = input.Wt;
            vm.Wc = input.Wc;
            vm.Wp = input.Wp;
            vm.TasteScore = input.TasteScore;
            vm.CreativityScore = input.CreativityScore;
            vm.PresentationScore = input.PresentationScore;
            vm.SelectedScoreID = input.SelectedScoreID;

            vm.WeightedScore = ScoringService.CalculateJudgeWeightedScore(
                vm.Wt, vm.Wc, vm.Wp,
                vm.TasteScore, vm.CreativityScore, vm.PresentationScore);

            return View("Index", vm);
        }

        // ── POST: Load existing score record ─────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LoadRecord(int scoreID)
        {
            var vm = BuildViewModel();
            vm.SelectedScoreID = scoreID;

            var scoreRecord = _db.JudgeScores.FirstOrDefault(js => js.ScoreID == scoreID);
            if (scoreRecord != null)
            {
                var round = _db.Rounds.FirstOrDefault(r => r.RoundID == scoreRecord.RoundID);
                if (round != null)
                {
                    vm.Wt = round.Wt;
                    vm.Wc = round.Wc;
                    vm.Wp = round.Wp;
                    vm.TasteScore = scoreRecord.TasteScore;
                    vm.CreativityScore = scoreRecord.CreativityScore;
                    vm.PresentationScore = scoreRecord.PresentationScore;
                    vm.LoadMessage = $"Loaded record: Score ID {scoreID}";
                }
            }

            return View("Index", vm);
        }

        // ────────────────────────────────────────────────────────
        private TestJudgeScoringViewModel BuildViewModel()
        {
            var scoreRecords = (
                from js in _db.JudgeScores
                join r in _db.Rounds on js.RoundID equals r.RoundID
                join p in _db.Participants on js.PartID equals p.PartID
                join j in _db.Judges on js.JudgeID equals j.JudgeID
                orderby r.RoundNumber, p.Name
                select new ScoreRecordDropdown
                {
                    ScoreID = js.ScoreID,
                    DisplayLabel = $"Round {r.RoundNumber} – {p.Name} (Judge: {j.JudgeName}) - Wt(Taste):{r.Wt:F2}"
                }
            ).ToList();

            return new TestJudgeScoringViewModel
            {
                ScoreRecords = scoreRecords
            };
        }
    }
}