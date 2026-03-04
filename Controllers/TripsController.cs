using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.Services;
using TripMeUp.ViewModels.Trips;

namespace TripMeUp.Controllers;

[Authorize]
public class TripsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IExpenseService _expenseService;
    private readonly ITripPdfService _pdfService;
    private readonly ISlugService _slugService;

    public TripsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IExpenseService expenseService, ITripPdfService pdfService, ISlugService slugService)
    {
        _db = db;
        _userManager = userManager;
        _expenseService = expenseService;
        _pdfService = pdfService;
        _slugService = slugService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var trips = await _db.Trips
            .Include(t => t.Owner)
            .Include(t => t.Members).ThenInclude(m => m.User)
            .Where(t => t.OwnerId == userId || t.Members.Any(m => m.UserId == userId && m.InviteStatus == InviteStatus.Accepted))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(trips);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateTripVM());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTripVM model)
    {
        if (!ModelState.IsValid) return View(model);

        var userId = _userManager.GetUserId(User)!;
        var trip = new Trip
        {
            Name = model.Name,
            Description = model.Description,
            Destination = model.Destination,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            OwnerId = userId,
            CoverColor = model.CoverColor,
            Status = TripStatus.Planning
        };
        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();

        // Generate slug now that we have the Id (used as tie-breaker for duplicates)
        trip.Slug = await _slugService.GenerateAsync(trip.Name, trip.Id);

        // Add owner as member
        _db.TripMembers.Add(new TripMember
        {
            TripId = trip.Id,
            UserId = userId,
            Role = MemberRole.Owner,
            InviteStatus = InviteStatus.Accepted
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Trip '{trip.Name}' created!";
        return RedirectToAction("Detail", new { id = trip.Id });
    }

    [HttpGet]
    [Route("Trips/{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var trip = await _db.Trips
            .Include(t => t.Owner)
            .Include(t => t.Members).ThenInclude(m => m.User)
            .Include(t => t.Flights).ThenInclude(f => f.AddedBy)
            .Include(t => t.Hotels).ThenInclude(h => h.AddedBy)
            .Include(t => t.Activities).ThenInclude(a => a.AddedBy)
            .Include(t => t.RentalCars).ThenInclude(r => r.AddedBy)
            .Include(t => t.Expenses).ThenInclude(e => e.PaidBy)
            .Include(t => t.Expenses).ThenInclude(e => e.Splits).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null) return NotFound();

        var isMember = trip.OwnerId == userId || trip.Members.Any(m => m.UserId == userId && m.InviteStatus == InviteStatus.Accepted);
        if (!isMember) return Forbid();

        var debts = await _expenseService.GetSimplifiedDebtsAsync(id);
        var balances = await _expenseService.CalculateBalancesAsync(id);
        var budgetByCategory = trip.Expenses
            .GroupBy(e => e.Category)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        var memberBalances = trip.Members
            .Where(m => m.InviteStatus == InviteStatus.Accepted)
            .Select(m => (
                Name: m.User.DisplayName,
                AvatarInitials: m.User.AvatarInitials,
                Balance: balances.TryGetValue(m.UserId, out var b) ? b : 0m
            ))
            .OrderByDescending(x => x.Balance)
            .ToList();

        var vm = new TripDetailVM
        {
            Trip = trip,
            IsOwner = trip.OwnerId == userId,
            IsMember = isMember,
            CurrentUserId = userId,
            TotalBudget = trip.Expenses.Sum(e => e.Amount),
            BudgetByCategory = budgetByCategory,
            SimplifiedDebts = debts.Select(d => (d.FromName, d.ToName, d.Amount)).ToList(),
            MemberBalances = memberBalances
        };

        return View(vm);
    }

    [HttpGet]
    [Route("Trips/{id:int}/Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();
        if (trip.OwnerId != userId) return Forbid();

        var vm = new CreateTripVM
        {
            Name = trip.Name,
            Description = trip.Description,
            Destination = trip.Destination,
            StartDate = trip.StartDate,
            EndDate = trip.EndDate,
            CoverColor = trip.CoverColor
        };
        ViewBag.TripId = id;
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{id:int}/Edit")]
    public async Task<IActionResult> Edit(int id, CreateTripVM model)
    {
        if (!ModelState.IsValid) { ViewBag.TripId = id; return View(model); }

        var userId = _userManager.GetUserId(User)!;
        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();
        if (trip.OwnerId != userId) return Forbid();

        if (trip.Name != model.Name)
            trip.Slug = await _slugService.GenerateAsync(model.Name, trip.Id);

        trip.Name = model.Name;
        trip.Description = model.Description;
        trip.Destination = model.Destination;
        trip.StartDate = model.StartDate;
        trip.EndDate = model.EndDate;
        trip.CoverColor = model.CoverColor;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Trip updated.";
        return RedirectToAction("Detail", new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Invite(int id, InviteMemberVM model)
    {
        var userId = _userManager.GetUserId(User)!;
        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();
        if (trip.OwnerId != userId) return Forbid();

        // Check if user already exists in the system
        var invitedUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
        if (invitedUser != null)
        {
            // Add directly as member
            var existing = await _db.TripMembers.FirstOrDefaultAsync(m => m.TripId == id && m.UserId == invitedUser.Id);
            if (existing == null)
            {
                _db.TripMembers.Add(new TripMember
                {
                    TripId = id,
                    UserId = invitedUser.Id,
                    Role = MemberRole.Member,
                    InviteStatus = InviteStatus.Pending
                });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Invitation sent to {model.Email}.";
            }
            else
            {
                TempData["Info"] = $"{model.Email} is already a member.";
            }
        }
        else
        {
            // Create invite token
            var token = Guid.NewGuid().ToString("N");
            _db.TripInvites.Add(new TripInvite
            {
                TripId = id,
                InvitedEmail = model.Email,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Invite link created for {model.Email}. Token: {token}";
        }

        return RedirectToAction("Detail", new { id });
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> InviteAccept(int id, string token)
    {
        var invite = await _db.TripInvites
            .Include(i => i.Trip)
            .FirstOrDefaultAsync(i => i.TripId == id && i.Token == token && !i.IsUsed && i.ExpiresAt > DateTime.UtcNow);

        if (invite == null)
        {
            TempData["Error"] = "This invite link is invalid or has expired.";
            return RedirectToAction("Index", "Home");
        }

        if (!User.Identity?.IsAuthenticated ?? true)
        {
            TempData["Info"] = "Please register or login to accept the invitation.";
            return RedirectToAction("Register", "Account");
        }

        var userId = _userManager.GetUserId(User)!;
        var user = await _userManager.GetUserAsync(User);

        if (user?.Email?.ToLower() != invite.InvitedEmail.ToLower())
        {
            TempData["Error"] = $"This invite was sent to {invite.InvitedEmail}. Please login with that email.";
            return RedirectToAction("Index", "Home");
        }

        var existing = await _db.TripMembers.FirstOrDefaultAsync(m => m.TripId == id && m.UserId == userId);
        if (existing == null)
        {
            _db.TripMembers.Add(new TripMember
            {
                TripId = id,
                UserId = userId,
                Role = MemberRole.Member,
                InviteStatus = InviteStatus.Accepted,
                RespondedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.InviteStatus = InviteStatus.Accepted;
            existing.RespondedAt = DateTime.UtcNow;
        }

        invite.IsUsed = true;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"You've joined {invite.Trip.Name}!";
        return RedirectToAction("Detail", new { id });
    }

    [HttpGet]
    [Route("Trips/{id:int}/ExportPdf")]
    public async Task<IActionResult> ExportPdf(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var trip = await _db.Trips
            .Include(t => t.Owner)
            .Include(t => t.Members).ThenInclude(m => m.User)
            .Include(t => t.Flights)
            .Include(t => t.Hotels)
            .Include(t => t.Activities)
            .Include(t => t.RentalCars)
            .Include(t => t.Expenses).ThenInclude(e => e.PaidBy)
            .Include(t => t.Expenses).ThenInclude(e => e.Splits).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null) return NotFound();

        var isMember = trip.OwnerId == userId || trip.Members.Any(m => m.UserId == userId && m.InviteStatus == InviteStatus.Accepted);
        if (!isMember) return Forbid();

        var totalBudget = trip.Expenses.Sum(e => e.Amount);
        var budgetByCategory = trip.Expenses
            .GroupBy(e => e.Category)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        var pdf = _pdfService.GenerateItinerary(trip, totalBudget, budgetByCategory);
        var fileName = $"{trip.Name.Replace(" ", "_")}_Itinerary.pdf";
        return File(pdf, "application/pdf", fileName);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptMembership(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var member = await _db.TripMembers.FirstOrDefaultAsync(m => m.TripId == id && m.UserId == userId);
        if (member == null) return NotFound();

        member.InviteStatus = InviteStatus.Accepted;
        member.RespondedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = "You've accepted the trip invitation!";
        return RedirectToAction("Detail", new { id });
    }
}
