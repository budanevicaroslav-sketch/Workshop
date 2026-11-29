using System.ComponentModel.DataAnnotations;

namespace Workshop.Models;

public class ProductCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву категорії виробу")]
    [StringLength(100, ErrorMessage = "Назва категорії не повинна перевищувати 100 символів")]
    public string Name { get; set; } = "";
}