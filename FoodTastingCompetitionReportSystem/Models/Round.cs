using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodTastingCompetitionReportSystem.Models
{
    [Table("Round")]
    public class Round
    {
        [Key]
        [Column("RoundID")]
        public int RoundID { get; set; }

        [Required]
        [Column("RoundNumber")]
        public int RoundNumber { get; set; }

        [Required]
        [Column("Description")]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// RoundType: "Judge" | "Vote" | "2in1"
        /// </summary>
        [Required]
        [Column("RoundType")]
        [StringLength(10)]
        public string RoundType { get; set; } = string.Empty;

        /// <summary>Weight of Judging Session score</summary>
        [Column("Wj")]
        public decimal Wj { get; set; } = 0;

        /// <summary>Weight of Voting Session score</summary>
        [Column("Wv")]
        public decimal Wv { get; set; } = 0;

        /// <summary>Weight of Taste component</summary>
        [Column("Wt")]
        public decimal Wt { get; set; } = 0;

        /// <summary>Weight of Creativity component</summary>
        [Column("Wc")]
        public decimal Wc { get; set; } = 0;

        /// <summary>Weight of Presentation component</summary>
        [Column("Wp")]
        public decimal Wp { get; set; } = 0;
    }
}