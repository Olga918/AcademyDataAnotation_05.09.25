using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyDataAnotation_05._09._25.Modeles
{
    [Table("Departments")]
    public class Department
    {
        [Key]
        [Column("departments_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("departments_financing", TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessage = "Financing cannot be negative")]
        public decimal Financing { get; set; } = 0;

        [Required]
        [StringLength(100)]
        [Column("departments_name")]
        public string Name { get; set; } = null!;
    }
}
