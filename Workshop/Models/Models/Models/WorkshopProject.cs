using System.ComponentModel.DataAnnotations;

namespace Workshop.Models;

public class WorkshopProject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву виробу")]
    [StringLength(150, ErrorMessage = "Назва виробу не повинна перевищувати 150 символів")]
    public string ProductName { get; set; } = "";      

    [Required(ErrorMessage = "Опишіть необхідні матеріали")]
    [StringLength(500, ErrorMessage = "Опис матеріалів не повинен перевищувати 500 символів")]
    public string MaterialsSummary { get; set; } = "";   

    [StringLength(1000, ErrorMessage = "Примітки не повинні перевищувати 1000 символів")]
    public string? Notes { get; set; }                 

    [Range(0, 1000000, ErrorMessage = "Собівартість матеріалів має бути від 0 до 1 000 000 грн")]
    public decimal MaterialCost { get; set; }        

    [Range(1, 2000000, ErrorMessage = "Ціна виробу має бути від 1 до 2 000 000 грн")]
    public decimal SalePrice { get; set; }

    public DateOnly StartedOn { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly DeadlineOn { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
    public DateOnly? CompletedOn { get; set; }              
         
    public ProjectStage Stage { get; set; } = ProjectStage.Draft;

    public int ProductCategoryId { get; set; }
    public ProductCategory? ProductCategory { get; set; }

    public int MasterId { get; set; }
    public Master? Master { get; set; }

    public string ProductNameSearch { get; set; } = "";
}