using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyDataAnotation_05._09._25.Modeles
{
    [Table("Faculties")]
    public class Faculty
    {
        [Key]
        [Column("faculties_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("faculties_name")]
        public string Name { get; set; } = null!;
    }
}
