using System.Collections.Generic;

namespace FoodTastingCompetitionReportSystem.Models
{
    // ============================================================
    // JUDGING SCREEN ViewModels
    // ============================================================

    public class JudgingScreenViewModel
    {
        public string? DataFilePath { get; set; }
        public string SelectedRoundType { get; set; } = "All Rounds";
        public int? SelectedRoundID { get; set; }
        public int TotalRounds { get; set; } = 0;
        public List<RoundResultRow> Results { get; set; } = new();
        public List<Round> Rounds { get; set; } = new();
        public string? Message { get; set; }
        public bool IsError { get; set; } = false;
    }

    public class RoundResultRow
    {
        public int Rank { get; set; }
        public decimal Score { get; set; }
        public string PartID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
    }

    // ============================================================
    // ORGANIZERS SCREEN ViewModels
    // ============================================================

    public class OrganizersScreenViewModel
    {
        public List<Participant> Participants { get; set; } = new();
        public string? SelectedPartID { get; set; }
        public ParticipantSummary? Summary { get; set; }
    }

    public class ParticipantSummary
    {
        public string PartID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;  // formatted "dd MMMM yyyy"
        public string Gender { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public string? FlagISOCode { get; set; }

        // Per-round scores and ranks
        public List<ParticipantRoundScore> RoundScores { get; set; } = new();

        // Overall
        public decimal TotalScore { get; set; }
        public int OverallRank { get; set; }   // among all participants
        public int OverallRankInCountry { get; set; }   // among same country
        public int OverallRankInGender { get; set; }   // among same gender

        // Public vote total (all Vote/2in1 rounds combined)
        public int TotalPublicVotes { get; set; }

        // Rank for All Vote Only Rounds
        public List<VoteRankRow> VoteRanks { get; set; } = new();
    }

    public class ParticipantRoundScore
    {
        public int RoundNumber { get; set; }
        public decimal Score { get; set; }
        public int Rank { get; set; }
    }

    public class VoteRankRow
    {
        public int Rank { get; set; }
        public string? FlagISOCode { get; set; }
        public string Country { get; set; } = string.Empty;
        public int NoOfVotes { get; set; }
    }

    // ============================================================
    // TEST JUDGE SCORING ViewModels
    // ============================================================

    public class TestJudgeScoringViewModel
    {
        // Weights input
        public decimal Wt { get; set; } = 0;
        public decimal Wc { get; set; } = 0;
        public decimal Wp { get; set; } = 0;

        // Scores input
        public decimal TasteScore { get; set; } = 0;
        public decimal CreativityScore { get; set; } = 0;
        public decimal PresentationScore { get; set; } = 0;

        // Computed result
        public decimal? WeightedScore { get; set; }

        // For loading existing score records
        public List<ScoreRecordDropdown> ScoreRecords { get; set; } = new();
        public int? SelectedScoreID { get; set; }
        public string? LoadMessage { get; set; }
    }

    public class ScoreRecordDropdown
    {
        public int ScoreID { get; set; }
        public string DisplayLabel { get; set; } = string.Empty;  // e.g. "Round 1 - John Doe (Judge: Alice)"
    }

    // ============================================================
    // IMPORT ViewModels
    // ============================================================

    public class ImportResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int RowsImported { get; set; }
    }
}