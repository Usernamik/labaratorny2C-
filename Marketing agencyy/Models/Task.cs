using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_agency7.Models
{
    public class Task
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Assignee { get; set; } = string.Empty; // аналітик, дизайнер, копірайтер

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // в роботі, на рев'ю, завершено

        [Required]
        [MaxLength(50)]
        public string Priority { get; set; } = string.Empty; // запуск о 13:00, на вечір

        // Зв'язок з Campaign
        [Required]
        public int CampaignId { get; set; }

        [ForeignKey("CampaignId")]
        public Campaign Campaign { get; set; } = null!;
    }
}