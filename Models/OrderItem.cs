
using System.ComponentModel.DataAnnotations;

namespace StoManager.Models
{
    public class OrderItem
    {
        [Required(ErrorMessage = "Введите название работы или запчасти")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "999999999",
            ErrorMessage = "Цена не может быть отрицательной")]
        public decimal Price { get; set; }

        [Range(1, 100000,
            ErrorMessage = "Количество должно быть больше нуля")]
        public int Quantity { get; set; } = 1;

        public decimal Total => Price * Quantity;
    }
}
