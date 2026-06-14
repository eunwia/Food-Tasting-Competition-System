using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodTastingCompetitionReportSystem.Models
{
    [Table("Judge")]
    public class Judge
    {
        [Key]
        [Column("JudgeID")]
        public int JudgeID { get; set; }

        [Required]
        [Column("JudgeName")]
        [StringLength(200)]
        public string JudgeName { get; set; } = string.Empty;

        [Column("Country")]
        [StringLength(100)]
        public string? Country { get; set; }
    }

    [Table("JudgeScore")]
    public class JudgeScore
    {
        [Key]
        [Column("ScoreID")]
        public int ScoreID { get; set; }

        [Required]
        [Column("RoundID")]
        public int RoundID { get; set; }

        [Required]
        [Column("PartID")]
        [StringLength(20)]
        public string PartID { get; set; } = string.Empty;

        [Required]
        [Column("JudgeID")]
        public int JudgeID { get; set; }

        [Column("TasteScore")]
        public decimal TasteScore { get; set; } = 0;

        [Column("CreativityScore")]
        public decimal CreativityScore { get; set; } = 0;

        [Column("PresentationScore")]
        public decimal PresentationScore { get; set; } = 0;
    }

    [Table("PublicVote")]
    public class PublicVote
    {
        [Key]
        [Column("VoteID")]
        public int VoteID { get; set; }

        [Required]
        [Column("RoundID")]
        public int RoundID { get; set; }

        /// <summary>Participant who got Rank 1 (3 points)</summary>
        [Required]
        [Column("Rank1PartID")]
        [StringLength(20)]
        public string Rank1PartID { get; set; } = string.Empty;

        /// <summary>Participant who got Rank 2 (2 points)</summary>
        [Required]
        [Column("Rank2PartID")]
        [StringLength(20)]
        public string Rank2PartID { get; set; } = string.Empty;

        /// <summary>Participant who got Rank 3 (1 point)</summary>
        [Required]
        [Column("Rank3PartID")]
        [StringLength(20)]
        public string Rank3PartID { get; set; } = string.Empty;
    }

    [Table("CountryFlag")]
    public class CountryFlag
    {
        [Key]
        [Column("Country")]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required]
        [Column("ISOCode")]
        [StringLength(5)]
        public string ISOCode { get; set; } = string.Empty;
    }
}