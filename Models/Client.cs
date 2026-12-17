
using System.ComponentModel.DataAnnotations;

namespace StoManager.Models
{
    public class Client
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Введите ФИО клиента")]
        [StringLength(100, ErrorMessage = "ФИО слишком длинное")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите номер телефона")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        public string Phone { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{FullName} ({Phone})";
        }
    }
}
