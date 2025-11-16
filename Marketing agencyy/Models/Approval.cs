using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_agency7.Models
{
    public class Approval
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string ApprovalObject { get; set; } = string.Empty; // креатив, оффер, медіаплан

        [Required]
        [MaxLength(500)]
        public string ApproversChain { get; set; } = string.Empty; 

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // очікується, затверджено, відхилено

        [MaxLength(1000)]
        public string Comments { get; set; } = string.Empty;

        public DateTime? StepDate { get; set; }

        // Зв'язок з Campaign
        [Required]
        public int CampaignId { get; set; }

        [ForeignKey("CampaignId")]
        public Campaign Campaign { get; set; } = null!;

        // Зв'язок з Creative (опціонально)
        public int? CreativeId { get; set; }

        [ForeignKey("CreativeId")]
        public Creative? Creative { get; set; }
    }
}