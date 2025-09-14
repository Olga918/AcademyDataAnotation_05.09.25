using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyDataAnotation_05._09._25.Modeles
{
    [Table("Study_Groups")]
    public class Group
    {
        [Key]
        [Column("Id_Groups")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        [Column("Name")]
        public string Name { get; set; } = null!;

        [Required]
        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
        [Column("Rating")]
        public int Rating { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Year must be between 1 and 5")]
        [Column("Year")]
        public int Year { get; set; }
    }
}
