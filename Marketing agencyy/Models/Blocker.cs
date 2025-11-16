using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_agency7.Models
{
    public class Blocker
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty; // чекаємо фото, оплату, логіни

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // активний, вирішено

        [Required]
        [MaxLength(100)]
        public string ResponsiblePerson { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ResolvedDate { get; set; }

        // Зв'язок з Campaign
        [Required]
        public int CampaignId { get; set; }

        [ForeignKey("CampaignId")]
        public Campaign Campaign { get; set; } = null!;
    }
}