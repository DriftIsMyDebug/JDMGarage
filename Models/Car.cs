
using System.ComponentModel.DataAnnotations;

namespace StoManager.Models
{
    public class Car
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ClientId { get; set; }

        [Required(ErrorMessage = "Укажите марку автомобиля")]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите модель автомобиля")]
        [StringLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите государственный номер")]
        [StringLength(15)]
        public string LicensePlate { get; set; } = string.Empty;

        [StringLength(17, MinimumLength = 17,
            ErrorMessage = "VIN должен содержать 17 символов")]
        public string Vin { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Brand} {Model} [{LicensePlate}]";
        }
    }
}
