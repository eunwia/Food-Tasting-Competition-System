using System;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using FoodTastingCompetitionReportSystem.Data;
using FoodTastingCompetitionReportSystem.Models;

namespace FoodTastingCompetitionReportSystem.Services
{
    public class ImportService
    {
        private readonly AppDbContext _db;

        private static readonly string[] RequiredTables =
        {
            "Participant", "Round", "Judge", "JudgeScore", "PublicVote"
        };

        public ImportService(AppDbContext db)
        {
            _db = db;
        }

        // Validate that the JSON file has all required table keys
        public bool ValidateFile(string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                string json = File.ReadAllText(filePath);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                foreach (var table in RequiredTables)
                {
                    if (!root.TryGetProperty(table, out _))
                    {
                        errorMessage = "invalid data file selected";
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                errorMessage = "invalid data file selected";
                return false;
            }
        }

        // Clear first, then import — returns total rows inserted
        public int Import(string filePath)
        {
            // Always clear before importing to avoid duplicate key errors
            ClearImportedTables();

            string json = File.ReadAllText(filePath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            int totalRows = 0;

            // ── 1. Participants ──────────────────────────────────
            if (root.TryGetProperty("Participant", out var partArr))
            {
                foreach (var item in partArr.EnumerateArray())
                {
                    _db.Participants.Add(new Participant
                    {
                        PartID = item.GetProperty("PartID").GetString()!,
                        Name = item.GetProperty("Name").GetString()!,
                        DateOfBirth = DateTime.Parse(item.GetProperty("DateOfBirth").GetString()!),
                        Gender = item.GetProperty("Gender").GetString()!,
                        Country = item.GetProperty("Country").GetString()!,
                        PhotoPath = item.TryGetProperty("PhotoPath", out var pp)
                                        ? pp.ValueKind == JsonValueKind.Null ? null : pp.GetString()
                                        : null
                    });
                    totalRows++;
                }
                _db.SaveChanges();
            }

            // ── 2. Rounds ────────────────────────────────────────
            if (root.TryGetProperty("Round", out var roundArr))
            {
                foreach (var item in roundArr.EnumerateArray())
                {
                    _db.Rounds.Add(new Round
                    {
                        RoundID = item.GetProperty("RoundID").GetInt32(),
                        RoundNumber = item.GetProperty("RoundNumber").GetInt32(),
                        Description = item.GetProperty("Description").GetString()!,
                        RoundType = item.GetProperty("RoundType").GetString()!,
                        Wj = item.TryGetProperty("Wj", out var wj) ? wj.GetDecimal() : 0,
                        Wv = item.TryGetProperty("Wv", out var wv) ? wv.GetDecimal() : 0,
                        Wt = item.TryGetProperty("Wt", out var wt) ? wt.GetDecimal() : 0,
                        Wc = item.TryGetProperty("Wc", out var wc) ? wc.GetDecimal() : 0,
                        Wp = item.TryGetProperty("Wp", out var wp) ? wp.GetDecimal() : 0,
                    });
                    totalRows++;
                }
                _db.SaveChanges();
            }

            // ── 3. Judges ────────────────────────────────────────
            if (root.TryGetProperty("Judge", out var judgeArr))
            {
                foreach (var item in judgeArr.EnumerateArray())
                {
                    _db.Judges.Add(new Judge
                    {
                        JudgeID = item.GetProperty("JudgeID").GetInt32(),
                        JudgeName = item.GetProperty("JudgeName").GetString()!,
                        Country = item.TryGetProperty("Country", out var c)
                                        ? c.ValueKind == JsonValueKind.Null ? null : c.GetString()
                                        : null
                    });
                    totalRows++;
                }
                _db.SaveChanges();
            }

            // ── 4. JudgeScores ───────────────────────────────────
            if (root.TryGetProperty("JudgeScore", out var scoreArr))
            {
                foreach (var item in scoreArr.EnumerateArray())
                {
                    _db.JudgeScores.Add(new JudgeScore
                    {
                        RoundID = item.GetProperty("RoundID").GetInt32(),
                        PartID = item.GetProperty("PartID").GetString()!,
                        JudgeID = item.GetProperty("JudgeID").GetInt32(),
                        TasteScore = item.TryGetProperty("TasteScore", out var ts) ? ts.GetDecimal() : 0,
                        CreativityScore = item.TryGetProperty("CreativityScore", out var cs) ? cs.GetDecimal() : 0,
                        PresentationScore = item.TryGetProperty("PresentationScore", out var ps) ? ps.GetDecimal() : 0,
                    });
                    totalRows++;
                }
                _db.SaveChanges();
            }

            // ── 5. PublicVotes ───────────────────────────────────
            if (root.TryGetProperty("PublicVote", out var voteArr))
            {
                foreach (var item in voteArr.EnumerateArray())
                {
                    _db.PublicVotes.Add(new PublicVote
                    {
                        RoundID = item.GetProperty("RoundID").GetInt32(),
                        Rank1PartID = item.GetProperty("Rank1PartID").GetString()!,
                        Rank2PartID = item.GetProperty("Rank2PartID").GetString()!,
                        Rank3PartID = item.GetProperty("Rank3PartID").GetString()!,
                    });
                    totalRows++;
                }
                _db.SaveChanges();
            }

            return totalRows;
        }

        // Deletes all importable data — does NOT touch Role, UserInfo, UserRole
        public void ClearImportedTables()
        {
            // Must delete in FK-safe order:
            // JudgeScore and PublicVote reference Round and Participant
            // Judge is referenced by JudgeScore
            // Round and Participant must be last
            _db.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 0");
            _db.Database.ExecuteSqlRaw("DELETE FROM JudgeScore");
            _db.Database.ExecuteSqlRaw("DELETE FROM PublicVote");
            _db.Database.ExecuteSqlRaw("DELETE FROM Judge");
            _db.Database.ExecuteSqlRaw("DELETE FROM Round");
            _db.Database.ExecuteSqlRaw("DELETE FROM Participant");
            _db.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 1");

            // Clear EF Core's tracked entities so it doesn't re-insert them
            _db.ChangeTracker.Clear();
        }
    }
}