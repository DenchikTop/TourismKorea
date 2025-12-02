using System.ComponentModel.DataAnnotations;

namespace TourismKorea.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        public string Phone { get; set; }

        public ClientStatus Status { get; set; } = ClientStatus.New;
        public int BookingCount { get; set; } = 0;
        public decimal TotalSpent { get; set; } = 0;
        public string Notes { get; set; }
        public string SecondaryEmail { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    public enum ClientStatus
    {
        New,
        Regular,
        VIP,
        Premium
    }
}
