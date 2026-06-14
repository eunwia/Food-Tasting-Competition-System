using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using FoodTastingCompetitionReportSystem.Data;
using FoodTastingCompetitionReportSystem.Models;

namespace FoodTastingCompetitionReportSystem.Services
{
    public class ScoringService
    {
        private readonly AppDbContext _db;

        public ScoringService(AppDbContext db)
        {
            _db = db;
        }

        // ────────────────────────────────────────────────────────
        // Weighted score for a single judge scoring record
        // W = (Wt×Taste + Wc×Creativity + Wp×Presentation) / n
        // n = number of components with non-zero weights
        // ────────────────────────────────────────────────────────
        public static decimal CalculateJudgeWeightedScore(
            decimal wt, decimal wc, decimal wp,
            decimal taste, decimal creativity, decimal presentation)
        {
            int nonZeroCount = (wt > 0 ? 1 : 0) + (wc > 0 ? 1 : 0) + (wp > 0 ? 1 : 0);
            if (nonZeroCount == 0) return 0;

            decimal sum = (wt * taste) + (wc * creativity) + (wp * presentation);
            return Math.Round(sum / nonZeroCount, 2);
        }

        // ────────────────────────────────────────────────────────
        // Judging session score = average of all judges' weighted scores
        // ────────────────────────────────────────────────────────
        public decimal GetJudgingSessionScore(int roundID, string partID)
        {
            var round = _db.Rounds.FirstOrDefault(r => r.RoundID == roundID);
            if (round == null) return 0;

            var scores = _db.JudgeScores
                .Where(js => js.RoundID == roundID && js.PartID == partID)
                .ToList();

            if (!scores.Any()) return 0;

            var judgeWeightedScores = scores.Select(js =>
                CalculateJudgeWeightedScore(
                    round.Wt, round.Wc, round.Wp,
                    js.TasteScore, js.CreativityScore, js.PresentationScore)
            );

            return Math.Round(judgeWeightedScores.Average(), 2);
        }

        // ────────────────────────────────────────────────────────
        // Vote session score = total accumulated points
        // Rank1 = 3pts, Rank2 = 2pts, Rank3 = 1pt
        // ────────────────────────────────────────────────────────
        public decimal GetVoteSessionScore(int roundID, string partID)
        {
            var votes = _db.PublicVotes.Where(v => v.RoundID == roundID).ToList();

            decimal total = 0;
            foreach (var v in votes)
            {
                if (v.Rank1PartID == partID) total += 3;
                if (v.Rank2PartID == partID) total += 2;
                if (v.Rank3PartID == partID) total += 1;
            }
            return total;
        }

        // ────────────────────────────────────────────────────────
        // Total public votes received (count of times participant appeared in any rank)
        // ────────────────────────────────────────────────────────
        public int GetTotalPublicVotes(string partID, List<int>? voteRoundIDs = null)
        {
            var query = _db.PublicVotes.AsQueryable();
            if (voteRoundIDs != null && voteRoundIDs.Any())
                query = query.Where(v => voteRoundIDs.Contains(v.RoundID));

            var votes = query.ToList();
            int count = 0;
            foreach (var v in votes)
            {
                if (v.Rank1PartID == partID) count++;
                if (v.Rank2PartID == partID) count++;
                if (v.Rank3PartID == partID) count++;
            }
            return count;
        }

        // ────────────────────────────────────────────────────────
        // Final round score
        // Judge-only: = JudgingSessionScore
        // Vote-only:  = VoteSessionScore
        // 2in1: = (Wj×JudgingScore + Wv×VoteScore) / n  (n = non-zero weights of Wj,Wv)
        // ────────────────────────────────────────────────────────
        public decimal GetRoundFinalScore(Round round, string partID)
        {
            switch (round.RoundType)
            {
                case "Judge":
                    return GetJudgingSessionScore(round.RoundID, partID);

                case "Vote":
                    return GetVoteSessionScore(round.RoundID, partID);

                case "2in1":
                    decimal jScore = GetJudgingSessionScore(round.RoundID, partID);
                    decimal vScore = GetVoteSessionScore(round.RoundID, partID);
                    int n = (round.Wj > 0 ? 1 : 0) + (round.Wv > 0 ? 1 : 0);
                    if (n == 0) return 0;
                    return Math.Round(((round.Wj * jScore) + (round.Wv * vScore)) / n, 2);

                default:
                    return 0;
            }
        }

        // ────────────────────────────────────────────────────────
        // Overall score = sum of final scores across specified rounds
        // ────────────────────────────────────────────────────────
        public decimal GetOverallScore(string partID, List<Round> rounds)
        {
            decimal total = 0;
            foreach (var round in rounds)
                total += GetRoundFinalScore(round, partID);
            return Math.Round(total, 2);
        }

        // ────────────────────────────────────────────────────────
        // Generate ranked results for Judging Screen
        // roundTypeFilter: "All Rounds" | "All Judge Only Rounds" |
        //                  "All Vote Only Rounds" | "All 2 in 1 Only Rounds"
        // roundID: null = all relevant rounds, specific ID = that round only
        // Returns max 12 records, ties share same rank, standard competition ranking
        // ────────────────────────────────────────────────────────
        public List<RoundResultRow> GenerateResults(string roundTypeFilter, int? roundID)
        {
            var allParticipants = _db.Participants.ToList();
            if (!allParticipants.Any()) return new List<RoundResultRow>();

            // Determine which rounds to include
            List<Round> applicableRounds;

            if (roundID.HasValue)
            {
                applicableRounds = _db.Rounds
                    .Where(r => r.RoundID == roundID.Value)
                    .ToList();
            }
            else
            {
                applicableRounds = roundTypeFilter switch
                {
                    "All Judge Only Rounds" => _db.Rounds.Where(r => r.RoundType == "Judge").ToList(),
                    "All Vote Only Rounds" => _db.Rounds.Where(r => r.RoundType == "Vote").ToList(),
                    "All 2 in 1 Only Rounds" => _db.Rounds.Where(r => r.RoundType == "2in1").ToList(),
                    _ => _db.Rounds.ToList()  // "All Rounds"
                };
            }

            if (!applicableRounds.Any())
                return new List<RoundResultRow>();

            // Calculate total score per participant
            var referenceDate = new DateTime(2025, 8, 1);
            var scoredList = allParticipants.Select(p => new
            {
                Participant = p,
                TotalScore = GetOverallScore(p.PartID, applicableRounds),
                Age = referenceDate.Year - p.DateOfBirth.Year
                              - (p.DateOfBirth.Date > referenceDate.AddYears(-(referenceDate.Year - p.DateOfBirth.Year)) ? 1 : 0)
            }).ToList();

            // Sort: Score DESC, Country ASC, Name ASC, Age DESC
            var sorted = scoredList
                .OrderByDescending(x => x.TotalScore)
                .ThenBy(x => x.Participant.Country)
                .ThenBy(x => x.Participant.Name)
                .ThenByDescending(x => x.Age)
                .ToList();

            // Assign ranks (standard competition: tied participants share rank, subsequent skipped)
            var results = new List<RoundResultRow>();
            int rank = 1;
            int count = 0;

            for (int i = 0; i < sorted.Count && results.Count < 12; i++)
            {
                count++;
                if (i > 0 && sorted[i].TotalScore != sorted[i - 1].TotalScore)
                    rank = count;

                results.Add(new RoundResultRow
                {
                    Rank = rank,
                    Score = sorted[i].TotalScore,
                    PartID = sorted[i].Participant.PartID,
                    Name = sorted[i].Participant.Name,
                    Country = sorted[i].Participant.Country,
                    Age = sorted[i].Age,
                    Gender = sorted[i].Participant.Gender
                });
            }

            return results;
        }

        // ────────────────────────────────────────────────────────
        // Get participant summary for Organizers Screen
        // ────────────────────────────────────────────────────────
        public ParticipantSummary? GetParticipantSummary(string partID)
        {
            var participant = _db.Participants.FirstOrDefault(p => p.PartID == partID);
            if (participant == null) return null;

            var allRounds = _db.Rounds.OrderBy(r => r.RoundNumber).ToList();
            var allParticipants = _db.Participants.ToList();

            var referenceDate = new DateTime(2025, 8, 1);
            // Per-round scores and ranks
            var roundScores = new List<ParticipantRoundScore>();
            foreach (var round in allRounds)
            {
                decimal score = GetRoundFinalScore(round, partID);

                // Rank in this round among all participants
                var roundScoresList = allParticipants
                    .Select(p => new 
                    { 
                        p.PartID, 
                        p.Country,
                        p.Name,
                        Score = GetRoundFinalScore(round, p.PartID),
                        Age = referenceDate.Year - p.DateOfBirth.Year
                              - (p.DateOfBirth.Date > referenceDate.AddYears(-(referenceDate.Year - p.DateOfBirth.Year)) ? 1 : 0)
                    })
                    .OrderByDescending(x => x.Score)
                    .ThenBy(x => x.Country)
                    .ThenBy(x => x.Name)
                    .ThenByDescending(x => x.Age)
                    .ToList();

                int roundRank = 1;
                for (int i = 0; i < roundScoresList.Count; i++)
                {
                    if (i > 0 && roundScoresList[i].Score != roundScoresList[i - 1].Score)
                        roundRank = i + 1;
                    if (roundScoresList[i].PartID == partID) break;
                }

                roundScores.Add(new ParticipantRoundScore
                {
                    RoundNumber = round.RoundNumber,
                    Score = score,
                    Rank = roundRank
                });
            }

            // Overall score
            decimal totalScore = GetOverallScore(partID, allRounds);

            // Overall rank among all participants
            int overallRank = GetRankAmong(partID, allParticipants.Select(p => p.PartID).ToList(), allRounds);

            // Rank within same country
            var countryPeers = allParticipants
                .Where(p => p.Country == participant.Country)
                .Select(p => p.PartID).ToList();
            int countryRank = GetRankAmong(partID, countryPeers, allRounds);

            // Rank within same gender
            var genderPeers = allParticipants
                .Where(p => p.Gender == participant.Gender)
                .Select(p => p.PartID).ToList();
            int genderRank = GetRankAmong(partID, genderPeers, allRounds);

            // Total public votes across all Vote / 2in1 rounds
            var voteRoundIDs = allRounds
                .Where(r => r.RoundType == "Vote" || r.RoundType == "2in1")
                .Select(r => r.RoundID).ToList();
            int totalVotes = GetTotalPublicVotes(partID, voteRoundIDs);

            // Vote-only round ranks
            var voteOnlyRounds = allRounds.Where(r => r.RoundType == "Vote").ToList();
            var voteRanks = new List<VoteRankRow>();
            if (voteOnlyRounds.Any())
            {
                var voteScores = allParticipants.Select(p => new
                {
                    p.PartID,
                    p.Country,
                    Score = voteOnlyRounds.Sum(r => GetVoteSessionScore(r.RoundID, p.PartID))
                })
                .OrderByDescending(x => x.Score)
                .ToList();

                int vRank = 1;
                for (int i = 0; i < voteScores.Count; i++)
                {
                    if (i > 0 && voteScores[i].Score != voteScores[i - 1].Score)
                        vRank = i + 1;

                    var flag = _db.CountryFlags.FirstOrDefault(cf => cf.Country == voteScores[i].Country);
                    voteRanks.Add(new VoteRankRow
                    {
                        Rank = vRank,
                        Country = voteScores[i].Country,
                        FlagISOCode = flag?.ISOCode,
                        NoOfVotes = (int)voteScores[i].Score
                    });
                }
            }

            var countryFlag = _db.CountryFlags.FirstOrDefault(cf => cf.Country == participant.Country);

            return new ParticipantSummary
            {
                PartID = participant.PartID,
                Name = participant.Name,
                DateOfBirth = participant.DateOfBirth.ToString("dd MMMM yyyy"),
                Gender = participant.Gender,
                Country = participant.Country,
                PhotoPath = participant.PhotoPath,
                FlagISOCode = countryFlag?.ISOCode,
                RoundScores = roundScores,
                TotalScore = totalScore,
                OverallRank = overallRank,
                OverallRankInCountry = countryRank,
                OverallRankInGender = genderRank,
                TotalPublicVotes = totalVotes,
                VoteRanks = voteRanks
            };
        }

        // Helper: get rank of partID among a group using overall score
        private int GetRankAmong(string partID, List<string> groupPartIDs, List<Round> rounds)
        {
            var referenceDate = new DateTime(2025, 8, 1);
            var participantsInGroup = _db.Participants.Where(p => groupPartIDs.Contains(p.PartID)).ToList();

            var scored = participantsInGroup
                .Select(p => new
                {
                    p.PartID,
                    p.Country,
                    p.Name,
                    TotalScore = GetOverallScore(p.PartID, rounds),
                    Age = referenceDate.Year - p.DateOfBirth.Year
                              - (p.DateOfBirth.Date > referenceDate.AddYears(-(referenceDate.Year - p.DateOfBirth.Year)) ? 1 : 0)
                })
                .OrderByDescending(x => x.TotalScore)
                .ThenBy(x => x.Country)
                .ThenBy(x => x.Name)
                .ThenByDescending(x => x.Age)
                .ToList();

            int rank = 1;
            for (int i = 0; i < scored.Count; i++)
            {
                if (i > 0 && scored[i].TotalScore != scored[i - 1].TotalScore)
                    rank = i + 1;
                if (scored[i].PartID == partID)
                    return rank;
            }
            return scored.Count;
        }
    }
}