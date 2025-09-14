using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyDataAnotation_05._09._25.Modeles
{
    [Table("Teachers")]
    public class Teacher
    {
        [Key]
        [Column("teachers_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("teachers_employment_date", TypeName = "date")]
        [DataType(DataType.Date)]
        public DateTime EmploymentDate { get; set; }

        [Required]
        [Column("teachers_name")]
        public string Name { get; set; } = null!;

        [Required]
        [Column("teachers_premium", TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessage = "Premium cannot be negative")]
        public decimal Premium { get; set; } = 0;

        [Required]
        [Column("teachers_salary", TypeName = "money")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Salary must be greater than 0")]
        public decimal Salary { get; set; }

        [Required]
        [Column("teachers_surname")]
        public string Surname { get; set; } = null!;
    }
}
