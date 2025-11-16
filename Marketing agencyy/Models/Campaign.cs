using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_agency7.Models
{
    public class Campaign
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Client { get; set; } = string.Empty;



        [Column(TypeName = "decimal(18,2)")]
        public decimal Budget { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // бриф, в роботі, запущено

        [MaxLength(100)]
        public string Goal { get; set; } = string.Empty; // продажі, ліди, впізнаваність

        // Навігаційні властивості
        public List<Task> Tasks { get; set; } = new();
        public List<Creative> Creatives { get; set; } = new();
        public List<Approval> Approvals { get; set; } = new();
        public List<Blocker> Blockers { get; set; } = new();
        
    }

}