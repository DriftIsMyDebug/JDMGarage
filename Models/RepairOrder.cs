
using System.ComponentModel.DataAnnotations;

namespace StoManager.Models
{
    public class RepairOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CarId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Принята";

        [StringLength(1000)]
        public string ProblemDescription { get; set; } = string.Empty;

        public List<OrderItem> Works { get; set; } = new();

        public List<OrderItem> Parts { get; set; } = new();

        public decimal TotalPrice =>
            (Works?.Sum(w => w.Total) ?? 0) +
            (Parts?.Sum(p => p.Total) ?? 0);
    }
}
