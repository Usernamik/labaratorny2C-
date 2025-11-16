using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_agency7.Models
{
    public class Creative
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(300)]
        public string FileName { get; set; } = string.Empty; 

        [Required]
        [MaxLength(100)]
        public string Format { get; set; } = string.Empty; // банер, відео, сторис

        [Required]
        [MaxLength(20)]
        public string Version { get; set; } = string.Empty; // v1, v2, final

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // чернетка, на затвердженні, затверджено

        [Required]
        [MaxLength(20)]
        public string LegalFlag { get; set; } = string.Empty; // зелений, жовтий, червоний

        // Зв'язок з Campaign
        [Required]
        public int CampaignId { get; set; }

        [ForeignKey("CampaignId")]
        public Campaign Campaign { get; set; } = null!;

        // Навігаційні властивості
        public List<Approval> Approvals { get; set; } = new();
    }
}
