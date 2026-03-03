using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.ViewModels.Items;

namespace TripMeUp.Controllers;

[Authorize]
public class HotelsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public HotelsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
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
    [Route("Trips/{tripId}/Hotels/Create")]
    public async Task<IActionResult> Create(int tripId)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        return View(new HotelVM { TripId = tripId, CheckInDate = DateTime.Today, CheckOutDate = DateTime.Today.AddDays(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Hotels/Create")]
    public async Task<IActionResult> Create(int tripId, HotelVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; return View(model); }

        var userId = _userManager.GetUserId(User)!;
        _db.Hotels.Add(new Hotel
        {
            TripId = tripId,
            AddedById = userId,
            Name = model.Name,
            Address = model.Address,
            CheckInDate = model.CheckInDate,
            CheckOutDate = model.CheckOutDate,
            RoomType = model.RoomType,
            PricePerNight = model.PricePerNight,
            BookingReference = model.BookingReference,
            Notes = model.Notes
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Hotel added.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpGet]
    [Route("Trips/{tripId}/Hotels/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var hotel = await _db.Hotels.FindAsync(id);
        if (hotel == null || hotel.TripId != tripId) return NotFound();

        return View(new HotelVM
        {
            TripId = tripId,
            HotelId = id,
            Name = hotel.Name,
            Address = hotel.Address,
            CheckInDate = hotel.CheckInDate,
            CheckOutDate = hotel.CheckOutDate,
            RoomType = hotel.RoomType,
            PricePerNight = hotel.PricePerNight,
            BookingReference = hotel.BookingReference,
            Notes = hotel.Notes
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Hotels/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id, HotelVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; model.HotelId = id; return View(model); }

        var hotel = await _db.Hotels.FindAsync(id);
        if (hotel == null || hotel.TripId != tripId) return NotFound();

        hotel.Name = model.Name;
        hotel.Address = model.Address;
        hotel.CheckInDate = model.CheckInDate;
        hotel.CheckOutDate = model.CheckOutDate;
        hotel.RoomType = model.RoomType;
        hotel.PricePerNight = model.PricePerNight;
        hotel.BookingReference = model.BookingReference;
        hotel.Notes = model.Notes;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Hotel updated.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Hotels/{id}/Delete")]
    public async Task<IActionResult> Delete(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var hotel = await _db.Hotels.FindAsync(id);
        if (hotel == null || hotel.TripId != tripId) return NotFound();

        _db.Hotels.Remove(hotel);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Hotel removed.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }
}
