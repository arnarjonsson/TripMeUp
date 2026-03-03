using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.ViewModels.Items;

namespace TripMeUp.Controllers;

[Authorize]
public class ActivitiesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ActivitiesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private async Task<bool> IsTripMember(int tripId)
    {
        var userId = _userManager.GetUserId(User)!;
        return await _db.TripMembers.AnyAsync(m => m.TripId == tripId && m.UserId == userId && m.InviteStatus == InviteStatus.Accepted)
            || await _db.Trips.AnyAsync(t => t.Id == tripId && t.OwnerId == userId);
    }

    [HttpGet]
    [Route("Trips/{tripId}/Activities/Create")]
    public async Task<IActionResult> Create(int tripId)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        return View(new ActivityVM { TripId = tripId, Date = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Activities/Create")]
    public async Task<IActionResult> Create(int tripId, ActivityVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; return View(model); }

        var userId = _userManager.GetUserId(User)!;
        _db.Activities.Add(new Activity
        {
            TripId = tripId,
            AddedById = userId,
            Name = model.Name,
            Description = model.Description,
            Location = model.Location,
            Date = model.Date,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            Price = model.Price,
            BookingReference = model.BookingReference,
            Notes = model.Notes
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Activity added.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpGet]
    [Route("Trips/{tripId}/Activities/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var activity = await _db.Activities.FindAsync(id);
        if (activity == null || activity.TripId != tripId) return NotFound();

        return View(new ActivityVM
        {
            TripId = tripId,
            ActivityId = id,
            Name = activity.Name,
            Description = activity.Description,
            Location = activity.Location,
            Date = activity.Date,
            StartTime = activity.StartTime,
            EndTime = activity.EndTime,
            Price = activity.Price,
            BookingReference = activity.BookingReference,
            Notes = activity.Notes
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Activities/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id, ActivityVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; model.ActivityId = id; return View(model); }

        var activity = await _db.Activities.FindAsync(id);
        if (activity == null || activity.TripId != tripId) return NotFound();

        activity.Name = model.Name;
        activity.Description = model.Description;
        activity.Location = model.Location;
        activity.Date = model.Date;
        activity.StartTime = model.StartTime;
        activity.EndTime = model.EndTime;
        activity.Price = model.Price;
        activity.BookingReference = model.BookingReference;
        activity.Notes = model.Notes;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Activity updated.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Activities/{id}/Delete")]
    public async Task<IActionResult> Delete(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var activity = await _db.Activities.FindAsync(id);
        if (activity == null || activity.TripId != tripId) return NotFound();

        _db.Activities.Remove(activity);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Activity removed.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }
}
