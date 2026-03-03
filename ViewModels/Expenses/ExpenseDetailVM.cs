using TripMeUp.Models;

namespace TripMeUp.ViewModels.Expenses;

public class ExpenseDetailVM
{
    public Expense Expense { get; set; } = null!;
    public string CurrentUserId { get; set; } = string.Empty;
    public bool IsTripOwner { get; set; }
}
