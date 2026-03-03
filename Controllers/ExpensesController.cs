using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.Services;
using TripMeUp.ViewModels.Expenses;

namespace TripMeUp.Controllers;

[Authorize]
public class ExpensesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IExpenseService _expenseService;

    public ExpensesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IExpenseService expenseService)
    {
        _db = db;
        _userManager = userManager;
        _expenseService = expenseService;
    }

    private async Task<bool> IsTripMember(int tripId)
    {
        var userId = _userManager.GetUserId(User)!;
        return await _db.TripMembers.AnyAsync(m => m.TripId == tripId && m.UserId == userId && m.InviteStatus == InviteStatus.Accepted)
            || await _db.Trips.AnyAsync(t => t.Id == tripId && t.OwnerId == userId);
    }

    [HttpGet]
    [Route("Trips/{tripId}/Expenses/Create")]
    public async Task<IActionResult> Create(int tripId)
    {
        if (!await IsTripMember(tripId)) return Forbid();

        var members = await _db.TripMembers
            .Include(m => m.User)
            .Where(m => m.TripId == tripId && m.InviteStatus == InviteStatus.Accepted)
            .ToListAsync();

        // Also include owner if not already in members
        var trip = await _db.Trips.Include(t => t.Owner).FirstAsync(t => t.Id == tripId);
        var memberItems = members.Select(m => new MemberSelectItem
        {
            UserId = m.UserId,
            DisplayName = m.User.DisplayName
        }).ToList();

        if (!memberItems.Any(m => m.UserId == trip.OwnerId))
        {
            memberItems.Insert(0, new MemberSelectItem { UserId = trip.OwnerId, DisplayName = trip.Owner.DisplayName });
        }

        var userId = _userManager.GetUserId(User)!;
        return View(new CreateExpenseVM
        {
            TripId = tripId,
            PaidById = userId,
            Date = DateTime.Today,
            Members = memberItems,
            CustomSplits = memberItems.Select(m => new MemberSplitVM { UserId = m.UserId, DisplayName = m.DisplayName }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Expenses/Create")]
    public async Task<IActionResult> Create(int tripId, CreateExpenseVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();

        // Reload members for redisplay on error
        var members = await _db.TripMembers
            .Include(m => m.User)
            .Where(m => m.TripId == tripId && m.InviteStatus == InviteStatus.Accepted)
            .ToListAsync();
        var trip = await _db.Trips.Include(t => t.Owner).FirstAsync(t => t.Id == tripId);
        var memberItems = members.Select(m => new MemberSelectItem { UserId = m.UserId, DisplayName = m.User.DisplayName }).ToList();
        if (!memberItems.Any(m => m.UserId == trip.OwnerId))
            memberItems.Insert(0, new MemberSelectItem { UserId = trip.OwnerId, DisplayName = trip.Owner.DisplayName });
        model.Members = memberItems;

        if (model.SplitType == SplitType.Custom)
        {
            var customTotal = model.CustomSplits.Sum(s => s.Amount);
            if (Math.Abs(customTotal - model.Amount) > 0.01m)
                ModelState.AddModelError("", $"Custom split amounts ({customTotal:C}) must equal total ({model.Amount:C}).");
        }

        if (!ModelState.IsValid) return View(model);

        var userId = _userManager.GetUserId(User)!;
        var expense = new Expense
        {
            TripId = tripId,
            Title = model.Title,
            Description = model.Description,
            Amount = model.Amount,
            Currency = model.Currency,
            Category = model.Category,
            PaidById = model.PaidById,
            Date = model.Date,
            SplitType = model.SplitType,
            ReceiptNote = model.ReceiptNote
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        List<ExpenseSplit> splits;
        if (model.SplitType == SplitType.Equal)
        {
            splits = _expenseService.CalculateEqualSplits(expense, members);
            // If owner is not in members, add them
            if (!members.Any(m => m.UserId == trip.OwnerId))
            {
                var allMembers = new List<TripMember>(members)
                {
                    new TripMember { UserId = trip.OwnerId, TripId = tripId }
                };
                splits = _expenseService.CalculateEqualSplits(expense, allMembers);
            }
        }
        else
        {
            splits = model.CustomSplits.Select(s => new ExpenseSplit
            {
                ExpenseId = expense.Id,
                UserId = s.UserId,
                Amount = s.Amount,
                IsPaid = s.UserId == model.PaidById
            }).ToList();
        }

        _db.ExpenseSplits.AddRange(splits);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Expense added.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpGet]
    [Route("Trips/{tripId}/Expenses/{id}")]
    public async Task<IActionResult> Detail(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();

        var expense = await _db.Expenses
            .Include(e => e.PaidBy)
            .Include(e => e.Splits).ThenInclude(s => s.User)
            .Include(e => e.Trip)
            .FirstOrDefaultAsync(e => e.Id == id && e.TripId == tripId);

        if (expense == null) return NotFound();

        var userId = _userManager.GetUserId(User)!;
        var trip = await _db.Trips.FindAsync(tripId);

        return View(new ExpenseDetailVM
        {
            Expense = expense,
            CurrentUserId = userId,
            IsTripOwner = trip?.OwnerId == userId
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Expenses/{id}/MarkPaid")]
    public async Task<IActionResult> MarkPaid(int tripId, int id, string splitUserId)
    {
        if (!await IsTripMember(tripId)) return Forbid();

        var split = await _db.ExpenseSplits
            .FirstOrDefaultAsync(s => s.ExpenseId == id && s.UserId == splitUserId);

        if (split == null) return NotFound();

        split.IsPaid = true;
        split.PaidAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Marked as paid.";
        return RedirectToAction("Detail", new { tripId, id });
    }
}
