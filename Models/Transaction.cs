using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required]
    [StringLength(60)]
    public string Category { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [Range(0.01, 1000000000)]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }

    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Display(Name = "Type")]
    public TransactionType TransactionType { get; set; }
}
