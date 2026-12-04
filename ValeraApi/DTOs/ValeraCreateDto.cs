using System.ComponentModel.DataAnnotations;

namespace ValeraApi.DTOs;

public class ValeraCreateDto
{
    [StringLength(
        100,
        ErrorMessage = "Имя должно содержать не более 100 символов.")]
    public string? Name { get; set; }

    [Range(0, 100, ErrorMessage = "Здоровье должно быть от 0 до 100.")]
    public int Health { get; set; } = 100;

    [Range(0, 100, ErrorMessage = "Алкоголь должен быть от 0 до 100.")]
    public int Alcohol { get; set; }

    [Range(-10, 10, ErrorMessage = "Жизнерадостность должна быть от -10 до 10.")]
    public int Happiness { get; set; }

    [Range(0, 100, ErrorMessage = "Усталость должна быть от 0 до 100.")]
    public int Fatigue { get; set; }

    [Range(-1_000_000, 1_000_000, ErrorMessage = "Деньги должны быть от -1 000 000 до 1 000 000.")]
    public decimal Money { get; set; }
}
