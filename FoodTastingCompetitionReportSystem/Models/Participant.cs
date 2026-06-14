using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodTastingCompetitionReportSystem.Models
{
    [Table("Participant")]
    public class Participant
    {
        [Key]
        [Column("PartID")]
        [StringLength(20)]
        public string PartID { get; set; } = string.Empty;

        [Required]
        [Column("Name")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("DateOfBirth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Column("Gender")]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Column("Country")]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Column("PhotoPath")]
        [StringLength(500)]
        public string? PhotoPath { get; set; }

        // Computed: Age as of 01 August 2025 (competition reference date)
        [NotMapped]
        public int Age
        {
            get
            {
                var referenceDate = new DateTime(2025, 8, 1);
                int age = referenceDate.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > referenceDate.AddYears(-age)) age--;
                return age;
            }
        }
    }
}