using TripMeUp.Models;

namespace TripMeUp.Services;

public interface IExpenseService
{
    List<ExpenseSplit> CalculateEqualSplits(Expense expense, List<TripMember> members);
    Task<Dictionary<string, decimal>> CalculateBalancesAsync(int tripId);
    Task<List<(string FromId, string FromName, string ToId, string ToName, decimal Amount)>> GetSimplifiedDebtsAsync(int tripId);
}
