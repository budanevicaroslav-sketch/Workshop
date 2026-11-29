using System.ComponentModel.DataAnnotations;

namespace Workshop.Models;

public class Master
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте ім'я та прізвище майстра")]
    [StringLength(120, ErrorMessage = "Ім'я майстра не повинно перевищувати 120 символів")]
    public string Name { get; set; } = "";
}