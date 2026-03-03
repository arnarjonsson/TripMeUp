using System.ComponentModel.DataAnnotations;
using TripMeUp.Models;

namespace TripMeUp.ViewModels.Expenses;

public class CreateExpenseVM
{
    public int TripId { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required, Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    public string Currency { get; set; } = "USD";
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;

    [Required]
    public string PaidById { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    public SplitType SplitType { get; set; } = SplitType.Equal;
    public string? ReceiptNote { get; set; }

    // For custom splits
    public List<MemberSplitVM> CustomSplits { get; set; } = new();

    // For dropdown population
    public List<MemberSelectItem> Members { get; set; } = new();
}

public class MemberSplitVM
{
    public string UserId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class MemberSelectItem
{
    public string UserId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
