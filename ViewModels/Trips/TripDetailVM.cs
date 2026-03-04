using TripMeUp.Models;

namespace TripMeUp.ViewModels.Trips;

public class TripDetailVM
{
    public Trip Trip { get; set; } = null!;
    public bool IsOwner { get; set; }
    public bool IsMember { get; set; }
    public string CurrentUserId { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public Dictionary<ExpenseCategory, decimal> BudgetByCategory { get; set; } = new();
    public List<(string FromName, string ToName, decimal Amount)> SimplifiedDebts { get; set; } = new();
    public List<(string Name, string AvatarInitials, decimal Balance)> MemberBalances { get; set; } = new();
}
