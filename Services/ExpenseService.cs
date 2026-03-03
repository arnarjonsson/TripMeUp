using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;

namespace TripMeUp.Services;

public class ExpenseService : IExpenseService
{
    private readonly ApplicationDbContext _db;

    public ExpenseService(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<ExpenseSplit> CalculateEqualSplits(Expense expense, List<TripMember> members)
    {
        if (members.Count == 0) return new List<ExpenseSplit>();

        var splitAmount = Math.Round(expense.Amount / members.Count, 2);
        var splits = members.Select(m => new ExpenseSplit
        {
            ExpenseId = expense.Id,
            UserId = m.UserId,
            Amount = splitAmount,
            IsPaid = m.UserId == expense.PaidById
        }).ToList();

        // Adjust for rounding difference
        var total = splits.Sum(s => s.Amount);
        var diff = expense.Amount - total;
        if (diff != 0 && splits.Count > 0)
            splits[0].Amount += diff;

        return splits;
    }

    public async Task<Dictionary<string, decimal>> CalculateBalancesAsync(int tripId)
    {
        var expenses = await _db.Expenses
            .Include(e => e.Splits)
            .Where(e => e.TripId == tripId)
            .ToListAsync();

        var balances = new Dictionary<string, decimal>();

        foreach (var expense in expenses)
        {
            // Payer gets credit for what others owe
            if (!balances.ContainsKey(expense.PaidById))
                balances[expense.PaidById] = 0;

            foreach (var split in expense.Splits)
            {
                if (!balances.ContainsKey(split.UserId))
                    balances[split.UserId] = 0;

                if (split.UserId != expense.PaidById && !split.IsPaid)
                {
                    balances[expense.PaidById] += split.Amount;
                    balances[split.UserId] -= split.Amount;
                }
            }
        }

        return balances;
    }

    public async Task<List<(string FromId, string FromName, string ToId, string ToName, decimal Amount)>> GetSimplifiedDebtsAsync(int tripId)
    {
        var balances = await CalculateBalancesAsync(tripId);

        var members = await _db.TripMembers
            .Include(m => m.User)
            .Where(m => m.TripId == tripId && m.InviteStatus == InviteStatus.Accepted)
            .ToDictionaryAsync(m => m.UserId, m => m.User.DisplayName);

        // Debt simplification algorithm
        var debtors = balances
            .Where(b => b.Value < 0)
            .OrderBy(b => b.Value)
            .Select(b => (Id: b.Key, Amount: -b.Value))
            .ToList();

        var creditors = balances
            .Where(b => b.Value > 0)
            .OrderByDescending(b => b.Value)
            .Select(b => (Id: b.Key, Amount: b.Value))
            .ToList();

        var result = new List<(string, string, string, string, decimal)>();
        int i = 0, j = 0;

        while (i < debtors.Count && j < creditors.Count)
        {
            var debtor = debtors[i];
            var creditor = creditors[j];
            var amount = Math.Min(debtor.Amount, creditor.Amount);

            if (amount > 0.01m)
            {
                var fromName = members.TryGetValue(debtor.Id, out var dn) ? dn : debtor.Id;
                var toName = members.TryGetValue(creditor.Id, out var cn) ? cn : creditor.Id;
                result.Add((debtor.Id, fromName, creditor.Id, toName, Math.Round(amount, 2)));
            }

            debtors[i] = (debtor.Id, debtor.Amount - amount);
            creditors[j] = (creditor.Id, creditor.Amount - amount);

            if (debtors[i].Amount < 0.01m) i++;
            if (creditors[j].Amount < 0.01m) j++;
        }

        return result;
    }
}
