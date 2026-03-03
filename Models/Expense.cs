namespace TripMeUp.Models;

public enum ExpenseCategory { Flight, Hotel, Activity, RentalCar, Food, Other }
public enum SplitType { Equal, Custom }

public class Expense
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;
    public string PaidById { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public SplitType SplitType { get; set; } = SplitType.Equal;
    public string? ReceiptNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Trip Trip { get; set; } = null!;
    public ApplicationUser PaidBy { get; set; } = null!;
    public ICollection<ExpenseSplit> Splits { get; set; } = new List<ExpenseSplit>();
}
